# yuyueapp V0.1 开发实施计划

> 目标：先完成商业级患者服务平台的工程骨架与“预约挂号”Mock 闭环，再接真实 HIS。
>
> 技术路线：患者端 UniApp + Vue3 + TypeScript；医院后台与服务端统一 .NET 10 + Blazor Web App。

---

## 1. V0.1 交付目标

V0.1 完成后应具备：

- 可启动的 Blazor 管理后台
- 可访问的 `/health`
- 可访问的 `/api/v1/*` 患者接口
- Mock HIS 数据源
- 患者端现代化首页
- 就诊人选择
- 科室列表
- 医生列表与医生详情
- 排班与号源
- 预约确认
- 我的预约
- 后台基础系统配置
- 接口调用日志框架

V0.1 不依赖真实 HIS 即可完成前后端联调。

---

## 2. 开发顺序

### Sprint 1：工程骨架

- 建立 `HospitalPatient.Web`
- 建立 Application / Domain / Infrastructure / Integrations
- Blazor 管理后台基础布局
- `/health`
- `/api/v1/home`
- 统一 API 响应模型
- TraceId
- Serilog 基础日志
- 开发环境配置

### Sprint 2：患者与挂号基础数据

- PlatformUser
- PatientBinding
- Department
- DoctorProfile
- Schedule DTO
- NumberSource DTO
- `IHisAdapter`
- `MockHisAdapter`
- 科室 API
- 医生 API
- 排班 API

### Sprint 3：预约闭环

- AppointmentOrder
- 预约确认
- 重复预约保护
- 创建预约
- 查询预约
- 取消预约
- 首页今日就诊状态
- Mock HIS 状态同步

### Sprint 4：Blazor 管理后台

- Dashboard
- 科室扩展资料
- 医生资料
- Banner
- 系统参数
- HIS 接口配置
- 接口日志
- 审计日志

### Sprint 5：真实 HIS 接口接入

- HIS 患者匹配
- 科室同步
- 医生同步
- 排班查询
- 号源查询
- 预约
- 取消预约
- 错误码映射
- 超时、重试与日志

---

## 3. 首批 API

```text
GET  /health
GET  /api/v1/home
GET  /api/v1/patients
POST /api/v1/patients
GET  /api/v1/departments
GET  /api/v1/departments/{id}/doctors
GET  /api/v1/doctors
GET  /api/v1/doctors/{id}
GET  /api/v1/schedules
POST /api/v1/appointments
GET  /api/v1/appointments
GET  /api/v1/appointments/{id}
POST /api/v1/appointments/{id}/cancel
```

统一返回：

```json
{
  "success": true,
  "code": "OK",
  "message": "",
  "data": {},
  "traceId": "00-..."
}
```

---

## 4. 首批患者端页面

```text
pages/home/index
pages/patient/list
pages/patient/edit
pages/registration/departments
pages/registration/doctors
pages/registration/doctor-detail
pages/registration/schedules
pages/registration/confirm
pages/appointment/list
pages/appointment/detail
pages/my/index
```

首页必须优先完成，因为后续所有功能入口都从首页统一组织。

---

## 5. 首页 Mock 数据

首页聚合接口暂时返回：

- 当前就诊人
- 今日预约
- 待缴费数量
- 新报告数量
- 高频服务入口
- 推荐专家
- 健康科普

后续真实接入时由 Application 层聚合 HIS / LIS / PACS / PEIS 等数据。

---

## 6. Blazor 后台首批页面

```text
/admin
/admin/dashboard
/admin/departments
/admin/doctors
/admin/banners
/admin/settings
/admin/integrations
/admin/integration-logs
/admin/audit-logs
```

V0.1 后台重点不是“功能多”，而是先建立统一布局、权限入口、表单规范、查询规范和日志入口。

---

## 7. 代码边界

### HospitalPatient.Web

只负责：

- Blazor UI
- HTTP API
- Authentication / Authorization
- Middleware
- Endpoint 映射

禁止把 HIS 调用逻辑直接写在 Razor 页面或 Endpoint 中。

### HospitalPatient.Application

负责：

- 用例编排
- DTO
- 服务接口
- 患者服务业务流程

### HospitalPatient.Domain

负责：

- 核心实体
- 值对象
- 状态机
- 关键业务规则

### HospitalPatient.Infrastructure

负责：

- EF Core
- SQL Server
- Redis
- 日志
- 文件存储
- 后台任务

### HospitalPatient.Integrations

负责：

- HIS
- LIS
- PACS
- EMR
- PEIS
- 电子票据
- 微信支付
- 微信消息

---

## 8. 当前 Mock 原则

Mock 不是临时代码随意写，而是实现正式接口契约。

例如：

```csharp
public interface IHisAdapter
{
    Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<DoctorDto>> GetDoctorsAsync(string departmentId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ScheduleDto>> GetSchedulesAsync(string doctorId, DateOnly date, CancellationToken cancellationToken);
    Task<AppointmentResultDto> CreateAppointmentAsync(CreateAppointmentCommand command, CancellationToken cancellationToken);
    Task CancelAppointmentAsync(string externalAppointmentId, CancellationToken cancellationToken);
}
```

第一阶段：

```text
IHisAdapter -> MockHisAdapter
```

正式接 HIS 后：

```text
IHisAdapter -> VendorHisAdapter
```

小程序与 Application 层不应因此修改。

---

## 9. 完成标准

V0.1 预约模块达到以下标准才进入真实 HIS 接入：

- 页面流程完整
- API 命名稳定
- DTO 稳定
- Mock 测试通过
- 重复提交有保护
- 所有请求有 TraceId
- 关键业务有日志
- 管理后台可查看接口状态
- 手机端交互通过实际微信开发者工具验证

---

## 10. 下一步

当前仓库下一步直接执行：

1. 创建 .NET 10 Blazor Web App 工程文件。
2. 建立 `/health` 和 `/api/v1/home`。
3. 创建 Application / Domain / Infrastructure / Integrations 类库。
4. 建立 `IHisAdapter` 和 `MockHisAdapter`。
5. 创建 UniApp 患者端首页原型。
