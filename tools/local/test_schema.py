"""Optional standalone test using Python 3 and an in-memory database."""
import sqlite3
from pathlib import Path

db = sqlite3.connect(":memory:")
db.execute("PRAGMA foreign_keys=ON")
sql = (Path(__file__).resolve().parents[2] /
       "src/HospitalPatient.Api/Infrastructure/LocalDatabase.sql").read_text(encoding="utf-8")

def seed():
    with db:
        for block in sql.split("-- next"):
            db.execute(block)

def value(query):
    return db.execute(query).fetchone()[0]

seed()
seed()
assert value("select count(*) from departments") == 4
assert value("select count(*) from doctors") == 5
assert value("select count(*) from doctor_schedules") == 70
assert value("select count(distinct visit_date) from doctor_schedules") == 7
assert value("select sum(booked_count) from doctor_schedules") == 1
assert value("select count(*) from appointments") == 1
duplicate = """insert into appointments select 'test','test',patient_id,patient_name,
schedule_id,status,active_key,created_at_utc,null from appointments where id='local-booking'"""
try:
    db.execute(duplicate)
except sqlite3.IntegrityError:
    pass
else:
    raise AssertionError("Duplicate booking accepted")
db.execute("update appointments set active_key=null,status='Cancelled'")
db.execute("update doctor_schedules set booked_count=0 where booked_count=1")
seed()
assert value("select sum(booked_count) from doctor_schedules") == 0
db.execute(duplicate.replace("schedule_id,status,active_key", "schedule_id,'Confirmed','ACTIVE'"))
assert value("select count(*) from appointments where active_key='ACTIVE'") == 1
assert not db.execute("pragma foreign_key_check").fetchall()
print("SQLite seed, repeat startup, unique booking, cancel and rebook OK")
