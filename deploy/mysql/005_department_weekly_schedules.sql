-- 科室七天循环排班迁移（MySQL 8）
-- 执行前请完整备份 hospital_patient 数据库。本脚本用于现有 001~004 结构升级。

USE hospital_patient;

-- 新建四个面向患者的科室，不重命名旧科室，避免历史预约的科室名称被改写。
INSERT INTO departments(id,name,location,summary,is_active) VALUES
('dept-internal','内科','门诊楼1层','内科常见疾病诊疗',1),
('dept-surgery','外科','门诊楼1层','外科常见疾病诊疗',1),
('dept-gynecology','妇科','门诊楼2层','妇科常见疾病诊疗',1),
('dept-pediatrics','儿科','门诊楼2层','儿科常见疾病诊疗',1)
ON DUPLICATE KEY UPDATE name=VALUES(name), summary=VALUES(summary), is_active=1;
UPDATE departments SET is_active=0
WHERE id NOT IN ('dept-internal','dept-surgery','dept-gynecology','dept-pediatrics');

-- 允许新排班不关联医生；旧医生排班记录仍保留 DoctorId。
ALTER TABLE doctor_schedules
    DROP FOREIGN KEY fk_schedules_doctor,
    MODIFY COLUMN doctor_id varchar(40) NULL,
    ADD COLUMN department_id varchar(40) NULL AFTER doctor_id,
    ADD COLUMN schedule_key varchar(120) NULL AFTER department_id;

UPDATE doctor_schedules s
JOIN doctors d ON d.id = s.doctor_id
SET s.department_id = d.department_id
WHERE s.department_id IS NULL;

ALTER TABLE doctor_schedules
    ADD CONSTRAINT fk_schedules_department
        FOREIGN KEY (department_id) REFERENCES departments(id),
    ADD UNIQUE KEY ux_schedules_schedule_key (schedule_key),
    ADD KEY ix_schedules_department_date_status (department_id, visit_date, status);

CREATE TABLE IF NOT EXISTS department_schedule_rules (
    id varchar(40) NOT NULL PRIMARY KEY,
    department_id varchar(40) NOT NULL,
    week_day tinyint NOT NULL COMMENT '1=周一 ... 7=周日',
    period varchar(20) NOT NULL COMMENT '上午 / 下午',
    start_time time NOT NULL,
    end_time time NOT NULL,
    is_active tinyint(1) NOT NULL DEFAULT 0,
    UNIQUE KEY ux_department_weekday_period (department_id, week_day, period),
    CONSTRAINT fk_department_schedule_rules_department
        FOREIGN KEY (department_id) REFERENCES departments(id),
    CONSTRAINT ck_department_schedule_weekday CHECK (week_day BETWEEN 1 AND 7),
    CONSTRAINT ck_department_schedule_period CHECK (period IN ('上午','下午')),
    CONSTRAINT ck_department_schedule_time CHECK (start_time < end_time)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 初始模板：周一至周六上午、下午开放；周日休息。
-- 医院管理员可在 Blazor「科室周期排班」页面调整，不会删除已有预约记录。
INSERT INTO department_schedule_rules
    (id, department_id, week_day, period, start_time, end_time, is_active)
SELECT
    LOWER(REPLACE(UUID(), '-', '')),
    d.id,
    days.week_day,
    periods.period,
    periods.start_time,
    periods.end_time,
    CASE WHEN days.week_day BETWEEN 1 AND 6 THEN 1 ELSE 0 END
FROM departments d
CROSS JOIN (
    SELECT 1 AS week_day UNION ALL SELECT 2 UNION ALL SELECT 3
    UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7
) days
CROSS JOIN (
    SELECT '上午' AS period, '08:00:00' AS start_time, '12:00:00' AS end_time
    UNION ALL
    SELECT '下午', '14:00:00', '17:30:00'
) periods
WHERE d.id IN ('dept-internal','dept-surgery','dept-gynecology','dept-pediatrics')
  AND NOT EXISTS (
      SELECT 1 FROM department_schedule_rules r
      WHERE r.department_id=d.id AND r.week_day=days.week_day AND r.period=periods.period
  );

-- 注意：
-- 1. doctor_schedules.total_slots 保留为兼容旧表结构，科室普通号排班使用 INT 最大值作为内部无限量哨兵，
--    患者端和管理端不展示/配置号源人数上限。
-- 2. appointments.schedule_id 仍关联 doctor_schedules.id，因此旧预约记录与取消流程得以保留。
-- 3. 新排班 doctor_id=NULL，department_id 有值，schedule_key 用于幂等防重。
