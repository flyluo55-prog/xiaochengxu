# yuyueapp / HospitalPatient

医院商业级患者服务平台。

## 当前开发策略

当前优先完成 **患者微信小程序完整产品模型**，暂不接医院真实接口。

阶段目标：

```text
先把产品做完整
   ↓
用 Mock 数据跑通全部患者流程
   ↓
确认页面 / 交互 / 字段模型
   ↓
再逐项接 HIS / LIS / PACS / EMR / PEIS / 票据 / 微信支付
```

这样可以避免一开始被厂商接口限制产品设计，后续接口接入时尽量只替换数据来源，不推翻患者端页面。

## 技术方向

项目采用 **.NET 10 + Blazor 全栈** 作为医院后台与服务端统一技术栈。

- 患者端：UniApp + Vue 3 + TypeScript（微信小程序，后续可扩展 H5）
- 医院管理后台：.NET 10 Blazor Web App
- 患者服务 API：ASP.NET Core API，与 Blazor Web App 同一服务宿主
- 业务层：.NET 10
- 数据访问：EF Core + SQL Server
- 缓存：Redis
- 日志：Serilog
- 后台任务：Hangfire / Quartz（二选一后定）
- 接口文档：OpenAPI
- 医院系统对接：HIS / LIS / PACS / EMR / PEIS / 电子票据适配层

> 微信小程序本身不能直接使用 Blazor，因此患者端继续采用 UniApp；除患者小程序外，医院后台、业务服务、API、数据访问和接口适配均统一使用 .NET。

## 项目组成

```text
yuyueapp
├─ apps
│  └─ patient-miniapp                 # UniApp 患者微信小程序
├─ src
│  ├─ HospitalPatient.Web            # Blazor Web App + /api/v1 患者 API
│  ├─ HospitalPatient.Application    # 应用服务、DTO、业务用例
│  ├─ HospitalPatient.Domain         # 领域模型、业务规则
│  ├─ HospitalPatient.Infrastructure # EF Core、Redis、日志、存储等
│  └─ HospitalPatient.Integrations   # HIS/LIS/PACS/EMR/PEIS/票据适配层
├─ tests
├─ docs
└─ deploy
```

## 患者端 Mock 模型现状

当前已建立以下页面和模拟数据：

### 一级入口

- 首页
- 就医
- 消息
- 我的

### 就诊前

- 就诊人管理 / 家属切换
- 预约挂号
- 我的预约
- 排队候诊
- 检查预约

### 就诊中与诊后

- 门急诊缴费
- 缴费记录
- 门诊病历
- 处方用药
- 检验报告
- 检查报告
- 体检报告入口
- 电子票据

### 健康与便民

- 体检套餐与模拟预约
- 科室 / 专家
- 就诊导航
- 健康科普
- 消息与医院公告
- 意见反馈 / 满意度

Mock 数据统一维护在：

```text
apps/patient-miniapp/src/mock/data.ts
```

患者端运行说明：

```text
apps/patient-miniapp/README.md
```

## Blazor 服务端

当前服务端已有基础骨架和 Mock HIS Adapter，现阶段不作为患者端模型开发的阻塞项。

启动：

```bash
cd src/HospitalPatient.Web
dotnet run
```

已有 / 规划接口：

```text
GET  /health
GET  /api/v1/home
GET  /api/v1/patients
GET  /api/v1/departments
GET  /api/v1/doctors
GET  /api/v1/schedules
POST /api/v1/appointments
GET  /api/v1/appointments
```

后续真实接口统一从：

```text
HospitalPatient.Integrations
```

接入，避免把厂商接口逻辑写进患者端或 Blazor 页面。

## 文档

- [项目总体规划](docs/PROJECT_PLAN.md)
- [小程序产品模型](docs/MINIAPP_PRODUCT_MODEL.md)
- [小程序商业功能范围](docs/MINIAPP_FUNCTION_SCOPE.md)
- [V0.1 开发实施计划](docs/DEVELOPMENT_PLAN.md)

> 当前阶段：患者小程序商业级 Mock 产品模型建设阶段。


## 医院排班管理后台（新增）

当前后台使用独立 Blazor Web App 作为管理界面，所有排班读写通过独立 ASP.NET Core WebAPI 完成；后台不直接访问数据库。

启动 API：

```powershell
$env:Admin__ApiKey = "替换为足够长的随机密钥"
cd src/HospitalPatient.Api
dotnet run
```

启动后台（新开终端，使用同一密钥）：

```powershell
$env:Admin__ApiKey = "替换为足够长的随机密钥"
cd src/HospitalPatient.Web
dotnet run
```

打开后台地址（以终端显示为准），进入“排班管理”。排班导入支持 .xlsx / .csv，先预览校验，再提交写库。导入字段和校验规则见 [排班导入说明](docs/SCHEDULE_IMPORT.md)，CSV 模板位于 `src/HospitalPatient.Web/wwwroot/templates/schedule-import-template.csv`。

本阶段不实现支付。导入排班会创建 `doctor_schedules` 记录，号源初始已预约数为 0，当前挂号费字段按 0 保存。后台 API Key 是开发期临时保护措施，正式部署前必须替换为管理员登录、角色权限和审计日志。
