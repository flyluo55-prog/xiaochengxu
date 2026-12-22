# HospitalPatient 医院预约挂号系统

基于 UniApp 患者端、ASP.NET Core WebAPI 和独立后台管理界面的医院预约挂号项目。当前阶段聚焦医院基础资料、医生排班、号源和预约流程，**暂不实现支付**。

## 技术架构

| 模块 | 技术 | 职责 |
|---|---|---|
| 患者端 | UniApp + Vue 3 + TypeScript | 患者查询医生、查看排班、预约和取消 |
| 管理后台 | .NET 10 Blazor Web App | 医院工作人员维护排班、批量导入排班 |
| 业务 API | ASP.NET Core WebAPI | 独立部署，向患者端和管理后台提供接口 |
| ORM | SqlSugar | API 数据访问 |
| 数据库 | MySQL 8 | 科室、医生、排班、预约数据 |
| Excel 导入 | ClosedXML | 读取 .xlsx，支持 CSV |

管理后台只通过 HTTP 调用独立 WebAPI，不直接访问数据库；患者端继续使用 UniApp，不需要迁移到 Blazor。

## 项目结构

```text
apps/
  patient-miniapp/                 # UniApp 患者端
src/
  HospitalPatient.Api/             # 独立 ASP.NET Core WebAPI + SqlSugar
    Booking/
      BookingEndpoints.cs
      BookingService.cs
      AdminScheduleEndpoints.cs
      ScheduleImportService.cs
      ScheduleImportContracts.cs
  HospitalPatient.Web/             # Blazor 管理后台（API Client）
    Components/Pages/Schedules.razor
    wwwroot/templates/              # 导入模板
  HospitalPatient.Application/
  HospitalPatient.Domain/
  HospitalPatient.Infrastructure/
  HospitalPatient.Integrations/
deploy/mysql/
  001_booking_schema.sql            # 新环境初始化结构及演示数据
  002_add_patient_name.sql          # 已有数据库增加预约患者姓名
docs/
  SCHEDULE_IMPORT.md
```

## 数据模型

当前保留既有四张核心表，不要求删除或重建：

- `departments`：科室
- `doctors`：医生
- `doctor_schedules`：医生出诊排班和号源容量
- `appointments`：患者预约记录

导入排班时新增 `doctor_schedules` 记录，`booked_count=0`、`status=Available`、`fee=0`。本阶段不提供支付、退款或收费接口。


## 患者端免登录预约

当前患者端不做账号注册、密码、短信或微信授权。首次预约时患者填写姓名，系统在小程序本机存储中生成并保存匿名患者标识；预约时将患者标识、姓名和排班 ID 发送给 API，预约记录保存患者姓名，后续使用同一设备可按匿名标识查询和取消自己的预约。患者姓名可在「我的 → 编辑」中修改。

该模式仅用于当前开发/演示阶段，不构成身份认证。清除小程序缓存或更换设备后无法自动找回原匿名标识；当前公开 API 也不能防止他人伪造标识查询记录。真实医院上线前必须增加实名核验、身份认证或安全的预约凭证查询机制，并限制敏感数据访问。

## 本地启动

### 1. 初始化 MySQL

执行：

```text
deploy/mysql/001_booking_schema.sql
```

如果是全新数据库，执行 `001_booking_schema.sql`。如果数据库已经按旧版本创建，只需额外执行一次 `002_add_patient_name.sql`，不要重新执行会影响已有结构的数据初始化操作。然后在 API 环境变量或安全配置中设置数据库连接字符串。不要将真实密码提交到 Git。

### 2. 启动独立 API

PowerShell：

```powershell
$env:ConnectionStrings__MySql = "Server=127.0.0.1;Port=3306;Database=hospital_patient;User=root;Password=你的密码;CharSet=utf8mb4;"
$env:Admin__ApiKey = "请替换为足够长的随机密钥"
cd src/HospitalPatient.Api
dotnet restore
dotnet run
```

API 默认开发地址为 `http://localhost:5000`，健康检查为 `/health`，OpenAPI 文档为 `/openapi/v1.json`。

### 3. 启动管理后台

新开一个 PowerShell 窗口，使用相同的 API Key：

```powershell
$env:Admin__ApiKey = "与 API 相同的随机密钥"
$env:Api__BaseUrl = "http://localhost:5000/"
cd src/HospitalPatient.Web
dotnet run
```

打开终端输出的 Blazor 地址，进入左侧「排班管理」菜单。

### 4. 启动患者端

```powershell
cd apps/patient-miniapp
npm install
npm run dev:mp-weixin
```

按患者端 README 使用微信开发者工具打开编译产物。

## 排班数据导入

管理后台地址：`/admin/schedules`。

支持 .xlsx 和 UTF-8 CSV，导入列如下：

| 列名 | 示例 |
|---|---|
| 科室名称 | 心血管内科 |
| 医生姓名 | 王建国 |
| 出诊日期 | 2026-12-22 |
| 时段 | 上午 / 下午 |
| 开始时间 | 08:30 |
| 结束时间 | 11:30 |
| 号源总数 | 20 |

导入流程：下载模板 → 上传文件 → 预览校验 → 修正错误 → 确认导入。

服务端校验科室和医生、日期范围、时间范围、号源数量、文件内重复/重叠排班及数据库已有排班冲突。预览不写数据库；提交时再次校验，整批事务提交或回滚，不覆盖已有排班。

详细规则见 [排班导入说明](docs/SCHEDULE_IMPORT.md)，模板位于 `src/HospitalPatient.Web/wwwroot/templates/schedule-import-template.csv`。

## 后台接口

后台接口通过请求头 `X-Admin-Key` 进行开发期保护：

- `GET /api/v1/admin/schedules?from=yyyy-MM-dd&to=yyyy-MM-dd`
- `POST /api/v1/admin/schedules/import/preview`（multipart/form-data，字段名 `file`）
- `POST /api/v1/admin/schedules/import/commit`（JSON）

`Admin__ApiKey` 必须在 API 和 Web 进程中设置为相同值。当前 API Key 仅为开发期访问门禁，正式部署前必须替换为管理员登录、角色权限、操作审计及密钥轮换机制。

## 当前开发范围

- [x] 独立 SqlSugar WebAPI
- [x] 患者端预约查询、创建和取消的基础接口
- [x] 独立 Blazor 管理后台骨架
- [x] 排班列表查询
- [x] Excel / CSV 排班导入、预览和校验
- [ ] 管理员身份认证和角色权限
- [ ] 科室、医生基础资料管理
- [ ] 排班调整、停诊和操作审计
- [ ] 预约管理工作台
- [ ] HIS 排班同步适配器

