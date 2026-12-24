# HospitalPatient 医院预约挂号系统

基于 UniApp 患者端、ASP.NET Core WebAPI、Blazor 管理后台、SqlSugar 和 MySQL 的预约挂号项目。当前阶段提供四个科室的普通号预约，不涉及支付。

## 技术架构

| 模块 | 技术 | 职责 |
|---|---|---|
| 患者端 | UniApp + Vue 3 + TypeScript | 手机号识别、选择科室/日期/时段、预约和预约记录 |
| 管理后台 | .NET 10 Blazor Web App | 配置科室七天循环排班 |
| 业务 API | ASP.NET Core WebAPI | 患者预约和周期排班接口 |
| ORM | SqlSugar | API 数据访问 |
| 数据库 | MySQL 8 | 患者、科室、医生历史数据、排班和预约 |

管理后台只通过 HTTP 调用独立 WebAPI，不直接访问数据库。

## 本次科室周期排班方案

- 科室固定为内科、外科、妇科、儿科。
- 每个科室按星期一至星期日配置上午、下午是否开放。
- 上午默认 08:00–12:00，下午默认 14:00–17:30。
- 仅提供普通号，不绑定医生。
- 不配置每日预约人数上限。
- 患者端只允许预约今天起未来 7 天（含今天）的排班。
- API 每小时检查并补齐未来 7 天排班；患者查询排班时也会触发一次幂等补齐。
- 初始模板为周一至周六上午、下午开放，周日休息。医院可在 Blazor「科室周期排班」页面调整。
- 修改规则时，尚未预约的自动排班会按新规则重建；已有预约的排班记录保留。
- 原医生、医生排班及历史预约记录不删除。旧预约继续保留原关联；新周期排班的 doctor_id 为 NULL。

### 患者预约流程

选择科室 → 选择未来7天日期 → 选择上午/下午普通号 → 填写姓名 → 确认预约。患者不需要选择医生。

### 关键 API

- `GET /api/v1/booking/departments`
- `GET /api/v1/booking/schedules?departmentId=d01&date=yyyy-MM-dd`
- `POST /api/v1/booking/appointments`
- `GET /api/v1/booking/appointments?patientId=...`
- `DELETE /api/v1/booking/appointments/{id}?patientId=...`
- `GET /api/v1/admin/schedule-rules`（需要 `X-Admin-Key`）
- `PUT /api/v1/admin/schedule-rules`（需要 `X-Admin-Key`）

## 数据库迁移

### 全新数据库

按顺序执行：
1. `deploy/mysql/001_booking_schema.sql`
2. `deploy/mysql/003_create_patients.sql`
3. `deploy/mysql/005_department_weekly_schedules.sql`

### 已部署的现有数据库

1. 先备份 `hospital_patient`。
2. 确认此前手机号患者迁移（004）已经完成。
3. 执行一次 `deploy/mysql/005_department_weekly_schedules.sql`。
4. 部署新版 API 和 Blazor。
5. 重新编译 UniApp 微信小程序。

005 会新增四个独立科室 ID（dept-internal、dept-surgery、dept-gynecology、dept-pediatrics），停用旧科室但不删除、不重命名，避免历史预约的科室名称被改写；为 doctor_schedules 增加 department_id 和 schedule_key，并允许 doctor_id 为空；新增每周规则表。旧 appointments、医生资料和旧排班记录保留。

**不要在现有数据库重新执行 001 初始化脚本。** 005 是针对既有表结构的一次性迁移。执行前请检查外键名称是否为 `fk_schedules_doctor`（来自项目原始 001 脚本）。

## 本地启动

### API

```powershell
$env:ConnectionStrings__MySql = "Server=127.0.0.1;Port=3306;Database=hospital_patient;User=root;Password=你的密码;CharSet=utf8mb4;"
$env:Admin__ApiKey = "替换为后台随机密钥"
cd src/HospitalPatient.Api
dotnet restore
dotnet run
```

### Blazor 管理后台

```powershell
$env:Admin__ApiKey = "与 API 相同的后台密钥"
$env:Api__BaseUrl = "http://localhost:5000/"
cd src/HospitalPatient.Web
dotnet run
```

打开后台的 `/admin/schedules` 配置周期规则。

### UniApp

```powershell
cd apps/patient-miniapp
npm install
npm run type-check
npm run dev:mp-weixin
```

## 当前开发边界

手机号识别仍是开发阶段的简化识别，不是生产级身份认证。正式上线真实患者数据前，必须接入短信或可信身份核验、服务端会话授权、管理员登录与角色权限、审计日志及生产级隐私保护。
