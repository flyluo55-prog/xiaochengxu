# 预约挂号模块（MySQL + ASP.NET Core）

## 本次实现

- MySQL 持久化科室、医生、排班和预约记录。
- ASP.NET Core Minimal API 提供科室、医生、排班、预约创建、预约查询和取消接口。
- 预约创建使用 InnoDB 事务及条件原子更新扣减号源，避免并发请求超卖。
- 唯一索引限制同一患者对同一排班只能有一个有效预约；取消后可重新预约。
- UniApp 挂号页和预约记录页改为调用 API。

## 初始化数据库

使用 MySQL 8.0，执行 deploy/mysql/001_booking_schema.sql。脚本会创建数据库、表和演示科室/医生/未来排班。

连接字符串通过环境变量配置，不要提交真实密码：

PowerShell:
$env:ConnectionStrings__MySql="Server=127.0.0.1;Port=3306;Database=hospital_patient;User=hospital_app;Password=你的密码;CharSet=utf8mb4;"

运行：
dotnet restore
dotnet run --project src/HospitalPatient.Web

## API

- GET /api/v1/booking/departments
- GET /api/v1/booking/doctors?departmentId=d01
- GET /api/v1/booking/schedules?doctorId=dr01
- POST /api/v1/booking/appointments
  JSON: {"patientId":"p001","scheduleId":"sch-dr01-am"}
- GET /api/v1/booking/appointments?patientId=p001
- DELETE /api/v1/booking/appointments/{id}?patientId=p001

## UniApp

开发环境默认 API 地址为 http://localhost:5000，可在 apps/patient-miniapp/.env.development 中修改。
生产环境 .env.production 默认为同源相对地址，推荐 Nginx 将 /api/ 反向代理到 ASP.NET Core 服务。

## 安全说明（上线前必须完成）

当前仓库尚未实现患者登录和身份认证，因此 patientId 是演示联调参数，不是可信身份。生产环境必须改为从服务端认证主体读取患者 ID，禁止信任客户端传入的 patientId。

上线前还需要补充：微信登录/医院统一身份认证、患者与就诊人授权、实名校验、预约幂等键、取消截止时间、爽约规则、操作审计、限流、告警、数据备份和真实 HIS 号源同步。当前演示数据不能直接用于真实医院预约。
