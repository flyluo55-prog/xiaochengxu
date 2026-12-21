# yuyueapp 医院患者服务平台项目规划

> 项目定位：面向医院正式生产环境的现代化、商业级患者服务平台。患者第一终端为微信小程序，医院后台与业务服务统一采用 .NET 10 + Blazor 全栈。
>
> 文档版本：V0.2  
> 更新日期：2026-09-03

---

## 1. 项目定位

`yuyueapp` 用于建设医院统一患者服务入口，不按“挂号小程序”或毕业设计项目建设，而是按照可长期运营、可持续扩展、可对接医院现有核心业务系统的正式生产平台设计。

核心服务范围：

- 微信登录与实名认证
- 就诊人管理
- 预约挂号
- 门急诊缴费
- 门诊病历查询
- 检验报告查询
- 检查报告查询
- 电子发票 / 电子票据
- 体检预约
- 体检报告查询
- 科室介绍
- 专家 / 医生介绍
- 健康科普
- 消息通知
- 后续扩展排队候诊、住院服务、院内导航等

核心原则：

> 患者服务平台负责统一身份、统一交互、统一订单、统一接口和统一审计，不重复建设 HIS、LIS、PACS、EMR、PEIS 已有的医疗业务主数据。

---

## 2. 技术路线

### 2.1 总体技术栈

| 层级 | 技术方案 |
|---|---|
| 微信患者端 | UniApp + Vue 3 + TypeScript |
| 医院管理后台 | .NET 10 Blazor Web App |
| 后端 API | ASP.NET Core，与 Blazor Web App 同一服务宿主 |
| 应用层 | .NET 10 |
| 领域层 | .NET 10 |
| ORM | EF Core |
| 生产数据库 | SQL Server |
| 缓存 | Redis |
| 日志 | Serilog |
| 接口文档 | OpenAPI |
| 后台任务 | Hangfire / Quartz，实施阶段二选一 |
| 文件与图片 | 本地受控存储或对象存储，后续根据医院环境确定 |
| 发布 | Linux + systemd / Docker 方案二选一，前置 Nginx |

### 2.2 为什么采用 Blazor 全栈

医院后台、服务端、接口适配和数据访问统一采用 .NET，可减少两套前端技术栈和两套工程体系的长期维护成本。

Blazor 管理后台主要承担：

- 运营工作台
- 科室维护
- 医生扩展资料维护
- 健康科普 CMS
- Banner / 首页运营位
- 用户与就诊人查询
- 预约订单查询
- 支付订单与对账
- HIS/LIS/PACS 接口配置
- 接口日志
- 审计日志
- 系统参数
- 运维诊断

微信小程序本身无法直接使用 Blazor，因此患者端继续使用 UniApp。除小程序 UI 外，其余核心系统统一为 .NET。

---

## 3. 总体架构

```text
                         微信患者小程序
                    UniApp + Vue3 + TypeScript
                              │
                              │ HTTPS / JSON
                              ▼
                ┌──────────────────────────────┐
                │ HospitalPatient.Web         │
                │ .NET 10 Blazor Web App      │
                │                              │
                │ /admin/*  Blazor 管理后台   │
                │ /api/v1/* 患者服务 API      │
                │ /health   健康检查           │
                └──────────────┬───────────────┘
                               │
              ┌────────────────┼────────────────┐
              ▼                ▼                ▼
     Application          Infrastructure     Integrations
       应用服务              基础设施          医院接口层
              │                                  │
              ▼                                  ▼
           Domain                     ┌──────────┼──────────┐
           领域模型                    HIS       LIS       PACS
                                      EMR       PEIS      电子票据
                                                   │
                                                   ▼
                                                微信支付
```

---

## 4. 解决方案结构

```text
yuyueapp
├─ apps
│  └─ patient-miniapp
│     ├─ src
│     │  ├─ pages
│     │  ├─ components
│     │  ├─ stores
│     │  ├─ services
│     │  ├─ types
│     │  └─ utils
│     └─ ...
│
├─ src
│  ├─ HospitalPatient.Web
│  │  ├─ Components
│  │  │  ├─ Layout
│  │  │  ├─ Pages
│  │  │  └─ Shared
│  │  ├─ Endpoints
│  │  ├─ Auth
│  │  ├─ Middleware
│  │  └─ Program.cs
│  │
│  ├─ HospitalPatient.Application
│  │  ├─ Abstractions
│  │  ├─ Appointments
│  │  ├─ Patients
│  │  ├─ Departments
│  │  ├─ Doctors
│  │  ├─ Payments
│  │  ├─ Reports
│  │  ├─ PhysicalExams
│  │  └─ Content
│  │
│  ├─ HospitalPatient.Domain
│  │  ├─ Users
│  │  ├─ Patients
│  │  ├─ Appointments
│  │  ├─ Orders
│  │  ├─ Payments
│  │  └─ Auditing
│  │
│  ├─ HospitalPatient.Infrastructure
│  │  ├─ Persistence
│  │  ├─ Caching
│  │  ├─ Logging
│  │  ├─ Messaging
│  │  └─ Storage
│  │
│  └─ HospitalPatient.Integrations
│     ├─ HIS
│     ├─ LIS
│     ├─ PACS
│     ├─ EMR
│     ├─ PEIS
│     ├─ Invoice
│     └─ WeChat
│
├─ tests
│  ├─ HospitalPatient.UnitTests
│  └─ HospitalPatient.IntegrationTests
│
├─ docs
└─ deploy
```

原则：**不建立独立 React 管理端，也不单独建立一个只负责 API 的 Web 工程。Blazor 管理后台与患者 API 共用一个 ASP.NET Core Host。**

---

## 5. 患者端产品信息架构

底部一级导航建议：

```text
首页 | 就医 | 消息 | 我的
```

### 5.1 首页

首页采用状态驱动，不采用传统医院小程序“几十个图标平铺”的形式。

固定高频入口：

- 预约挂号
- 门急诊缴费
- 报告查询
- 门诊病历
- 电子票据
- 体检服务
- 科室
- 专家

患者存在业务待办时，首页优先出现状态卡：

- 今日就诊
- 当前候诊
- 待缴费
- 新报告
- 新体检报告
- 即将开始的预约

### 5.2 就医

- 预约挂号
- 我的预约
- 排队候诊（后续）
- 门急诊缴费
- 缴费记录
- 门诊病历
- 检验报告
- 检查报告
- 电子票据

### 5.3 消息

- 预约成功
- 就诊提醒
- 缴费通知
- 报告完成
- 体检提醒
- 系统公告

### 5.4 我的

- 当前用户
- 就诊人管理
- 我的预约
- 我的缴费
- 我的报告
- 我的病历
- 我的体检
- 电子票据
- 用户协议
- 隐私政策
- 常见问题
- 长辈模式（后续）

---

## 6. 一期业务范围

一期目标不是一次接完所有医院系统，而是先把预约挂号链路完整跑通。

### 6.1 一期必须完成

1. 微信登录框架
2. 用户中心
3. 就诊人管理
4. 院区
5. 科室
6. 医生 / 专家
7. 医生详情
8. 日期排班
9. 号源
10. 预约确认
11. 我的预约
12. 取消预约
13. 首页状态聚合
14. Blazor 管理后台基础框架
15. 科室扩展资料管理
16. 医生扩展资料管理
17. Banner / 公告
18. 系统参数
19. HIS 接口配置
20. 接口调用日志
21. 审计日志

### 6.2 一期开发策略

初期 HIS 接口尚未全部明确时，建立：

```text
IHisAdapter
  ├─ MockHisAdapter
  └─ VendorHisAdapter（取得接口后实现）
```

Mock 与真实 HIS 必须使用同一组 Application 层契约，避免后期重写患者端。

---

## 7. 医院接口适配层

业务代码禁止直接调用某一家厂商接口。

统一定义接口：

```text
IHisAdapter
ILisAdapter
IPacsAdapter
IEmrAdapter
IPeisAdapter
IInvoiceAdapter
IWeChatPaymentService
```

例如挂号业务：

```text
微信小程序
   ↓
/api/v1/appointments
   ↓
AppointmentApplicationService
   ↓
IHisAdapter
   ↓
当前医院 HIS 厂商实现
```

未来更换 HIS 时，上层接口保持不变，仅新增或替换对应 Adapter。

---

## 8. 预约挂号设计

```text
选择就诊人
   ↓
选择院区
   ↓
选择科室
   ↓
选择医生 / 普通门诊
   ↓
选择日期
   ↓
选择排班和号源
   ↓
确认信息
   ↓
如需支付 -> 微信支付
   ↓
HIS 确认预约 / 挂号
   ↓
生成平台预约记录
```

主数据原则：

- 科室：HIS 为主，可增加平台展示扩展字段。
- 医生：HIS 为主，头像、简介、擅长允许平台扩展。
- 排班：HIS 为准。
- 号源：HIS 为准。
- 费用：HIS 为准。
- 停诊：HIS 为准。

平台不得独立维护正式号源库存。

---

## 9. 后续业务阶段

### 二期：缴费与票据

- 门急诊待缴费
- 微信支付
- 支付回调
- HIS 结算
- 缴费记录
- 退款
- 对账中心
- 电子票据

### 三期：病历与报告

- 门诊病历
- LIS 检验报告
- PACS/RIS 检查报告
- 新报告提醒
- 结构化异常指标展示

### 四期：体检

- 体检套餐
- 体检预约
- 我的体检
- 体检须知
- 体检报告

### 五期：运营与体验

- 健康科普
- 医院微官网
- 就诊指南
- 长辈模式
- 排队候诊
- 院内导航

### 六期：住院服务

- 住院信息
- 住院预交金
- 每日清单
- 住院报告
- 出院服务

---

## 10. 支付与订单

门急诊缴费和挂号支付必须采用完整状态机。

至少区分：

- 平台业务订单状态
- 微信支付状态
- HIS 结算状态
- 退款状态
- 对账状态

必须具备：

- 幂等
- 防重复支付
- 回调验签
- 重复回调保护
- HIS 超时补偿
- 支付成功但 HIS 失败的重试
- 自动对账
- 手工补单
- 完整操作日志

禁止仅使用 `Paid = true/false` 表示完整支付业务状态。

---

## 11. 数据设计原则

平台数据库保存的是患者服务平台自身数据和必要索引，不替代医院业务系统数据库。

平台主要保存：

- PlatformUser
- PatientBinding
- DepartmentProfile
- DoctorProfile
- Banner
- Article
- AppointmentOrder
- PaymentOrder
- PaymentTransaction
- RefundRecord
- MessageRecord
- IntegrationLog
- AuditLog
- SystemSetting

病历、检验、检查、号源、费用等核心数据原则上实时或按业务需要从医院系统读取。

---

## 12. 安全要求

正式生产版必须考虑：

- 全站 HTTPS
- 微信登录凭证只在服务端交换
- AppSecret 不进入小程序代码
- JWT / Session 生命周期管理
- 接口权限校验
- 就诊人访问授权校验
- 身份证、手机号脱敏
- 重要敏感字段加密存储
- 接口防重放
- 支付验签
- API 限流
- 防重复提交
- 审计日志
- 管理员角色权限
- 管理后台操作留痕
- Dev / Test / Prod 配置隔离
- 密钥不进入 Git 仓库

---

## 13. Blazor 管理后台规划

管理后台使用 Blazor Web App，第一版包含：

```text
工作台
├─ 今日用户
├─ 今日预约
├─ 接口成功率
├─ 待处理异常
└─ 系统健康状态

患者服务
├─ 用户查询
├─ 就诊人查询
├─ 预约记录
└─ 后续支付订单

医院内容
├─ 科室管理
├─ 医生资料
├─ Banner
├─ 健康科普
└─ 就诊指南

接口中心
├─ HIS 配置
├─ LIS 配置
├─ PACS 配置
├─ PEIS 配置
├─ 电子票据配置
├─ 接口日志
└─ Mock / 正式接口切换

系统管理
├─ 用户与角色
├─ 参数配置
├─ 审计日志
└─ 系统诊断
```

后台 UI 原则：简洁、低信息噪声、响应式、支持大屏工作台，但不追求过度动画。

---

## 14. API 版本与规范

患者 API 统一：

```text
/api/v1/*
```

首批接口：

```text
GET  /health
GET  /api/v1/home
GET  /api/v1/patients
POST /api/v1/patients
GET  /api/v1/departments
GET  /api/v1/doctors
GET  /api/v1/doctors/{id}
GET  /api/v1/schedules
POST /api/v1/appointments
GET  /api/v1/appointments
GET  /api/v1/appointments/{id}
POST /api/v1/appointments/{id}/cancel
```

统一响应建议包含：

```json
{
  "success": true,
  "code": "OK",
  "message": "",
  "data": {},
  "traceId": "..."
}
```

---

## 15. 首页商业化体验要求

首页不是菜单页，而是患者状态中心。

优先级建议：

1. 当前就诊人
2. 今日就诊 / 当前候诊
3. 待缴费
4. 新报告
5. 高频服务
6. 专家推荐
7. 健康科普

视觉要求：

- 医院品牌色作为主色
- 白底 + 浅灰层级
- 大面积留白
- 少渐变
- 减少图标数量
- 关键按钮突出
- 卡片圆角统一
- 字号适合中老年患者
- 后续提供长辈模式

---

## 16. V0.1 里程碑

### M1：工程初始化

- .NET 10 Solution
- Blazor Web App
- Application / Domain / Infrastructure / Integrations 分层
- UniApp 患者端
- 基础日志
- OpenAPI
- 健康检查

### M2：预约 Mock 闭环

- 首页 Mock
- 就诊人
- 科室
- 医生
- 医生详情
- 排班
- 号源
- 预约
- 我的预约

### M3：Blazor 管理后台

- 后台登录
- Dashboard
- 科室扩展资料
- 医生扩展资料
- Banner
- 系统配置
- 接口日志

### M4：HIS 正式接入

- HIS Adapter
- 患者匹配
- 科室
- 医生
- 排班
- 号源
- 预约
- 取消预约
- 异常补偿

完成 M4 后形成可供医院内部测试的第一版。

---

## 17. 当前立即执行顺序

1. 初始化 .NET 10 Solution。
2. 建立 `HospitalPatient.Web` Blazor Web App。
3. 建立 Application、Domain、Infrastructure、Integrations 类库。
4. 建立 `MockHisAdapter`。
5. 建立 `/health`。
6. 建立 `/api/v1/home` Mock 聚合接口。
7. 初始化 UniApp 患者端。
8. 完成现代化首页 Mock。
9. 完成科室、医生、排班、预约流程。
10. 再开始接真实 HIS。

---

## 18. 暂不在第一阶段解决的事项

以下事项不阻塞项目启动，后续确认：

- 医院正式名称、Logo、品牌色
- HIS 厂商与接口方式
- LIS 厂商与接口方式
- PACS/RIS 厂商与接口方式
- EMR 病历接口
- PEIS 体检接口
- 电子票据平台厂商
- 微信商户号与支付方案
- 是否需要医保移动支付
- 生产服务器与域名
- 是否 Docker 化
- 对象存储方案

这些信息后续逐项补充到 `docs`，不影响当前先完成工程骨架和 Mock 原型。
