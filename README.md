# HospitalPatient 医院预约挂号系统

基于 UniApp 患者端、ASP.NET Core WebAPI、Blazor 管理后台、SqlSugar 和 MySQL 的预约挂号项目。当前阶段聚焦科室、医生、排班、号源和预约流程，暂不实现支付。

## 技术架构

| 模块 | 技术 | 职责 |
|---|---|---|
| 患者端 | UniApp + Vue 3 + TypeScript | 身份号识别、查询排班、预约、查看预约 |
| 管理后台 | .NET 10 Blazor Web App | 医院工作人员维护排班、批量导入 |
| 业务 API | ASP.NET Core WebAPI | 患者端和管理后台业务接口 |
| ORM | SqlSugar | API 数据访问 |
| 数据库 | MySQL 8 | 患者、科室、医生、排班、预约数据 |
| Excel 导入 | ClosedXML | 读取 .xlsx 和 CSV |

管理后台只通过 HTTP 调用独立 WebAPI，不直接访问数据库。

## 项目结构

```text
apps/patient-miniapp/                 # UniApp 患者端
src/HospitalPatient.Api/              # 独立 ASP.NET Core WebAPI + SqlSugar
  Booking/                            # 预约、排班接口
  PatientAuth/                        # 身份证号识别及患者自动建档
  Infrastructure/Entities.cs          # SqlSugar 实体
src/HospitalPatient.Web/              # Blazor 管理后台
deploy/mysql/
  001_booking_schema.sql               # 新环境初始化业务表
  002_add_patient_name.sql             # 旧数据库增加预约姓名
  003_create_patients.sql              # 新增患者身份档案表
docs/SCHEDULE_IMPORT.md
```

## 患者身份识别（开发方案 A）

患者端启动后首先显示身份证号输入页。输入 18 位中国居民身份证号码并通过校验后：

1. API 使用服务端 HMAC-SHA256 密钥计算身份证号摘要。
2. 根据摘要查找患者档案；首次出现则自动创建患者记录。
3. 患者表保存内部 UUID、身份证号摘要、脱敏身份证号、由证件号推算的出生日期和性别。
4. 不保存身份证号码原文，也不把身份证号放入 URL。
5. 小程序只在内存中保存本次运行的患者会话；关闭或切到后台时清除，重新打开需要再次输入。
6. 预约时填写患者姓名，姓名写入患者档案和预约记录。

接口：

- `POST /api/v1/patient/auth/login`：请求体 `{"identityNo":"18位身份证号码"}`，识别或自动注册患者。
- `POST /api/v1/booking/appointments`：预约时提交 `patientId`、`patientName`、`scheduleId`。
- `GET /api/v1/booking/appointments?patientId=...`：读取预约记录。
- `DELETE /api/v1/booking/appointments/{id}?patientId=...`：取消预约。

### 非常重要的安全边界

方案 A 仅用于无真实患者数据的本地开发演示。仅输入身份证号码不构成身份认证，任何知道他人身份证号码的人都可能冒用其身份。当前患者预约查询/取消接口使用客户端传入的内部 patientId，也没有真实会话令牌保护，不能用于生产环境或真实患者信息。

正式上线前必须改为短信/人工/可信身份源二次核验，使用服务端签发并验证的短期会话令牌，对所有患者数据接口执行服务端授权、频率限制和审计。不要在生产环境收集真实身份证号码。

## 数据库

### 全新数据库

执行 `deploy/mysql/001_booking_schema.sql`，再执行 `deploy/mysql/003_create_patients.sql`。

### 已有数据库

保留现有科室、医生、排班和预约数据。若旧数据库尚未增加预约姓名列，先执行一次 `002_add_patient_name.sql`；然后执行一次 `003_create_patients.sql`。

旧版匿名 `local_...` 预约记录会保留，但由于历史数据没有经过身份证核验，不能安全地自动映射到新患者档案。

## 本地启动

### 1. 启动 MySQL

确保数据库 `hospital_patient` 已初始化，并已执行对应迁移。

### 2. 启动 API

PowerShell：

```powershell
$env:ConnectionStrings__MySql = "Server=127.0.0.1;Port=3306;Database=hospital_patient;User=root;Password=你的密码;CharSet=utf8mb4;"
$env:Admin__ApiKey = "替换为后台随机密钥"
# HMAC 密钥至少 32 字节，使用随机值并长期保持不变；不要提交真实密钥到 Git。
$env:PatientIdentity__HashKey = "请设置至少32字节的随机密钥"
cd src/HospitalPatient.Api
dotnet restore
dotnet run
```

API 默认开发地址为 `http://localhost:5000`，健康检查为 `/health`，OpenAPI 文档为 `/openapi/v1.json`。

HMAC 密钥一旦更换，既有身份证号摘要将无法重新匹配，除非执行专门的密钥轮换迁移。请妥善备份密钥。

### 3. 启动管理后台

新开 PowerShell 窗口：

```powershell
$env:Admin__ApiKey = "与 API 相同的后台密钥"
$env:Api__BaseUrl = "http://localhost:5000/"
cd src/HospitalPatient.Web
dotnet run
```

按终端输出地址打开后台，进入「排班管理」。

### 4. 启动患者端

```powershell
cd apps/patient-miniapp
npm install
npm run dev:mp-weixin
```

使用微信开发者工具打开编译产物进行本地预览；当前不接入微信登录授权。

## 排班数据导入

后台地址：`/admin/schedules`。支持 .xlsx 和 UTF-8 BOM CSV，流程为下载模板、上传、预览校验、确认导入。详细规则见 `docs/SCHEDULE_IMPORT.md`。

## 后台接口

后台接口使用请求头 `X-Admin-Key` 进行开发期保护：

- `GET /api/v1/admin/schedules?from=yyyy-MM-dd&to=yyyy-MM-dd`
- `POST /api/v1/admin/schedules/import/preview`
- `POST /api/v1/admin/schedules/import/commit`

正式部署前必须替换为管理员登录、角色权限和操作审计。

## 当前开发范围

- [x] 独立 SqlSugar WebAPI
- [x] 身份证号识别及首次自动创建患者档案（仅开发演示）
- [x] 患者端每次启动重新输入身份证号
- [x] 患者预约记录查询、取消和姓名保存
- [x] Blazor 排班管理及 Excel / CSV 导入
- [ ] 生产级患者身份核验和会话认证
- [ ] 管理员身份认证和角色权限
- [ ] 科室、医生基础资料管理
- [ ] 排班调整、停诊和操作审计
- [ ] HIS 排班同步
