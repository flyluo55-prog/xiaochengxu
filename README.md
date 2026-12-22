# HospitalPatient 医院预约挂号系统

基于 UniApp 患者端、ASP.NET Core WebAPI、Blazor 管理后台、SqlSugar 和 MySQL 的预约挂号项目。当前阶段聚焦科室、医生、排班、号源和预约流程，暂不实现支付。

## 技术架构

| 模块 | 技术 | 职责 |
|---|---|---|
| 患者端 | UniApp + Vue 3 + TypeScript | 手机号识别、查询排班、预约、查看预约 |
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
  PatientAuth/                        # 手机号识别、自动建档及短信接口占位
  Infrastructure/Entities.cs          # SqlSugar 实体
src/HospitalPatient.Web/              # Blazor 管理后台
deploy/mysql/
  001_booking_schema.sql               # 新环境初始化业务表
  002_add_patient_name.sql             # 旧数据库增加预约姓名
  003_create_patients.sql              # 新环境创建手机号患者表
  004_migrate_patients_to_phone.sql     # 已有身份证患者表迁移为手机号结构
docs/SCHEDULE_IMPORT.md
```

## 患者手机号识别（开发阶段）

患者端启动后首先显示手机号输入页：

1. 输入 11 位中国大陆手机号，API 校验格式。
2. API 按手机号查询患者档案；首次出现则自动创建患者记录。
3. 患者表使用内部 UUID 作为主键，手机号设置唯一索引。
4. 小程序只在内存中保存本次运行的患者会话；关闭或切到后台时清除，重新打开需要再次输入手机号。
5. 预约时填写患者姓名，姓名写入患者档案和预约记录。
6. 预约、排班查询、取消预约等现有功能继续保留。

当前手机号仅用于开发阶段的患者识别，不验证号码归属。仅输入手机号不能证明操作者拥有该号码，因此只允许使用虚构测试数据，不能用于真实患者预约记录、病历或检查报告。

### 患者认证 API

- `POST /api/v1/patient/auth/login`：手机号识别或首次自动注册，请求体 `{"phoneNumber":"13800138000"}`。
- `POST /api/v1/patient/auth/sms/send`：短信发送接口占位，当前返回 HTTP 501 `SMS_NOT_CONFIGURED`，不会发送短信。
- `POST /api/v1/patient/auth/sms/verify`：短信验证码校验接口占位，当前返回 HTTP 501 `SMS_NOT_CONFIGURED`。
- `POST /api/v1/booking/appointments`：预约时提交 `patientId`、`patientName`、`scheduleId`。
- `GET /api/v1/booking/appointments?patientId=...`：读取预约记录。
- `DELETE /api/v1/booking/appointments/{id}?patientId=...`：取消预约。

短信服务暂不接入，不需要配置短信供应商账号或密钥。后续接入时应实现短信服务提供者、验证码存储与过期、频率限制、错误次数限制，并将登录接口升级为手机号 + 短信验证码验证，签发服务端短期会话凭证。

### 安全边界

当前免验证码手机号识别只是开发便利功能，不是身份认证。知道他人手机号的人可以冒用患者身份；现有预约查询和取消接口仍通过客户端传入 patientId 定位记录，没有服务端会话授权。因此不要在生产环境收集真实患者数据。正式上线前必须接入短信或可信身份核验、服务端会话令牌、患者数据授权、HTTPS、审计及手机号脱敏。

## 数据库迁移

### 全新数据库

按顺序执行：

1. `deploy/mysql/001_booking_schema.sql`
2. `deploy/mysql/003_create_patients.sql`

### 从旧身份证识别版本升级

先备份数据库，再执行：

1. 如旧数据库尚未增加预约姓名列，执行一次 `002_add_patient_name.sql`。
2. 执行一次 `004_migrate_patients_to_phone.sql`。

迁移会保留原 patients 记录的内部 ID、患者姓名以及全部 appointments 预约记录，不删除预约数据；会删除身份证摘要、脱敏身份证号、性别和出生日期字段，并增加可空手机号和唯一索引。旧患者记录没有可信手机号，手机号保持 NULL，不会被自动分配号码；旧预约仍保留原 patient_id，但不能自动归属到新手机号账号。需要由可信的医院工作流程核对后再补录手机号。

不要在已有数据库上重新执行初始化脚本来代替迁移。004 是一次性迁移脚本，执行前请备份并确认当前表结构。

## 本地启动

### 1. 启动 MySQL

确保数据库 `hospital_patient` 已初始化，并已执行对应 SQL。

### 2. 启动 API

PowerShell：

```powershell
$env:ConnectionStrings__MySql = "Server=127.0.0.1;Port=3306;Database=hospital_patient;User=root;Password=你的密码;CharSet=utf8mb4;"
$env:Admin__ApiKey = "替换为后台随机密钥"
cd src/HospitalPatient.Api
dotnet restore
dotnet run
```

不再需要 `PatientIdentity__HashKey` 或身份证 HMAC 密钥。

API 默认开发地址为 `http://localhost:5000`，健康检查为 `/health`，OpenAPI 文档为 `/openapi/v1.json`。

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
- [x] 手机号识别及首次自动创建患者档案（仅开发演示）
- [x] 预留短信发送和验证码校验 API（尚未接入供应商）
- [x] 患者端每次启动重新输入手机号
- [x] 患者预约记录查询、取消和姓名保存
- [x] Blazor 排班管理及 Excel / CSV 导入
- [ ] 生产级短信验证和患者会话认证
- [ ] 管理员身份认证和角色权限
- [ ] 科室、医生基础资料管理
- [ ] 排班调整、停诊和操作审计
- [ ] HIS 排班同步
