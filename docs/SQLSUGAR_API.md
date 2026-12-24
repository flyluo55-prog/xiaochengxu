# 独立预约挂号 WebAPI（SqlSugar + MySQL）

## 项目定位

`src/HospitalPatient.Api` 是独立 ASP.NET Core WebAPI，不依赖 Blazor 后台项目，也不引用原 EF Core Infrastructure 项目。UniApp 直接调用该 API。

- .NET 10
- SqlSugarCore 5.1.4.169
- MySQL 8.0
- 保持现有 `hospital_patient` 数据库及四张表结构不变
- API 默认监听 `http://localhost:5000`

## 数据库

不需要重新建表，不要重新执行建表脚本。请继续使用已有的：

- departments
- doctors
- doctor_schedules
- appointments

实体通过 SqlSugar 的 `SugarTable` / `SugarColumn` 显式映射到原有 snake_case 字段，尤其是 `is_active`、`department_id`、`visit_date`、`booked_count`、`appointment_no` 等。

连接字符串通过环境变量覆盖，避免把真实数据库密码提交到仓库：

PowerShell:
`$env:ConnectionStrings__MySql="Server=127.0.0.1;Port=3306;Database=hospital_patient;User=root;Password=你的密码;CharSet=utf8mb4;"`

## 启动

在仓库根目录：

`dotnet restore src/HospitalPatient.Api/HospitalPatient.Api.csproj`

`dotnet run --project src/HospitalPatient.Api/HospitalPatient.Api.csproj`

健康检查：`http://localhost:5000/health`

OpenAPI JSON：`http://localhost:5000/openapi/v1.json`

科室接口：`http://localhost:5000/api/v1/booking/departments`

## API 路由

- GET `/api/v1/booking/departments`
- GET `/api/v1/booking/doctors?departmentId=d01`
- GET `/api/v1/booking/schedules?doctorId=dr01&date=2026-12-22`
- POST `/api/v1/booking/appointments`，JSON：`{"patientId":"p001","scheduleId":"sch-dr01-am"}`
- GET `/api/v1/booking/appointments?patientId=p001`
- DELETE `/api/v1/booking/appointments/{id}?patientId=p001`

## 并发与数据安全

预约创建在事务中执行条件原子更新，只在号源未满且排班可预约时增加 booked_count；数据库现有唯一索引继续防止同一患者同一排班存在多个 ACTIVE 预约。取消操作在同一事务内更新预约状态并释放号源。

## 生产环境前置事项

当前 patientId 仍是演示联调参数，不是可信身份。上线前必须接入微信/医院统一身份认证，从服务端认证主体取得患者身份，增加就诊人授权、实名校验、预约幂等键、取消时间规则、审计、限流、HIS 号源同步和备份策略。
