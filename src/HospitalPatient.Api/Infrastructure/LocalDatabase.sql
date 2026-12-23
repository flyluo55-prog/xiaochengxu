CREATE TABLE IF NOT EXISTS departments(
 id TEXT PRIMARY KEY, name TEXT NOT NULL, location TEXT, summary TEXT, is_active INTEGER NOT NULL DEFAULT 1);
-- next
CREATE TABLE IF NOT EXISTS doctors(
 id TEXT PRIMARY KEY, department_id TEXT NOT NULL REFERENCES departments(id), name TEXT NOT NULL,
 title TEXT NOT NULL, specialty TEXT, avatar_url TEXT, is_active INTEGER NOT NULL DEFAULT 1);
-- next
CREATE TABLE IF NOT EXISTS patients(
 id TEXT PRIMARY KEY, phone_number TEXT NOT NULL UNIQUE, patient_name TEXT,
 created_at_utc DATETIME NOT NULL, updated_at_utc DATETIME NOT NULL, is_active INTEGER NOT NULL DEFAULT 1);
-- next
CREATE TABLE IF NOT EXISTS doctor_schedules(
 id TEXT PRIMARY KEY, doctor_id TEXT NOT NULL REFERENCES doctors(id), visit_date DATETIME NOT NULL,
 period TEXT NOT NULL, start_time TIME NOT NULL, end_time TIME NOT NULL,
 total_slots INTEGER NOT NULL CHECK(total_slots>0), booked_count INTEGER NOT NULL DEFAULT 0
 CHECK(booked_count BETWEEN 0 AND total_slots), fee NUMERIC NOT NULL, status TEXT NOT NULL DEFAULT 'Available');
-- next
CREATE INDEX IF NOT EXISTS ix_local_schedule ON doctor_schedules(doctor_id,visit_date,status);
-- next
CREATE TABLE IF NOT EXISTS appointments(
 id TEXT PRIMARY KEY, appointment_no TEXT NOT NULL UNIQUE, patient_id TEXT NOT NULL REFERENCES patients(id),
 patient_name TEXT NOT NULL, schedule_id TEXT NOT NULL REFERENCES doctor_schedules(id),
 status TEXT NOT NULL, active_key TEXT, created_at_utc DATETIME NOT NULL, cancelled_at_utc DATETIME,
 UNIQUE(patient_id,schedule_id,active_key));
-- next
INSERT OR IGNORE INTO departments(id,name,location,summary) VALUES
 ('d01','心血管内科','门诊楼3层','心血管疾病'),('d02','消化内科','门诊楼4层','消化系统疾病'),
 ('d03','神经内科','门诊楼3层','头痛及眩晕'),('d04','骨科','门诊楼2层','关节与运动损伤');
-- next
INSERT OR IGNORE INTO doctors(id,department_id,name,title,specialty) VALUES
 ('dr01','d01','王建国','主任医师','冠心病'),('dr02','d01','李敏','副主任医师','高血压'),
 ('dr03','d02','陈伟','主任医师','消化内科'),('dr04','d03','周宁','主任医师','神经内科'),
 ('dr05','d04','林晨','主治医师','骨科');
-- next
INSERT OR IGNORE INTO patients(id,phone_number,patient_name,created_at_utc,updated_at_utc)
 VALUES('local-demo','13800000001','测试患者',datetime('now'),datetime('now'));
-- next
WITH days(n) AS (VALUES(0),(1),(2),(3),(4),(5),(6)),
 periods(code,label,t1,t2) AS (VALUES('am','上午','08:30:00','11:30:00'),('pm','下午','14:00:00','17:00:00')),
 slots AS (SELECT d.id AS doc, datetime('now','localtime','start of day','+'||n||' days') AS day,
 code,label,t1,t2 FROM doctors d CROSS JOIN days CROSS JOIN periods WHERE d.id IN ('dr01','dr02','dr03','dr04','dr05'))
INSERT OR IGNORE INTO doctor_schedules(id,doctor_id,visit_date,period,start_time,end_time,total_slots,fee)
 SELECT doc||'-'||date(day)||'-'||code,doc,day,label,t1,t2,20,35 FROM slots
 WHERE NOT EXISTS (SELECT 1 FROM doctor_schedules s WHERE s.doctor_id=doc AND date(s.visit_date)=date(day)
 AND time(s.start_time)<t2 AND time(s.end_time)>t1);
-- next
INSERT OR IGNORE INTO appointments(id,appointment_no,patient_id,patient_name,schedule_id,status,active_key,created_at_utc)
 SELECT 'local-booking','LOCAL-001','local-demo','测试患者',id,'Confirmed','ACTIVE',datetime('now')
 FROM doctor_schedules WHERE id='dr01-'||date('now','localtime','+1 day')||'-am' AND booked_count<total_slots;
-- next
UPDATE doctor_schedules SET booked_count=booked_count+1 WHERE changes()=1
 AND id=(SELECT schedule_id FROM appointments WHERE id='local-booking');
