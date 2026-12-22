USE hospital_patient;

-- Additive migration: keep the existing four core tables and existing appointments.
ALTER TABLE appointments
    ADD COLUMN patient_name varchar(80) NOT NULL DEFAULT '' AFTER patient_id;
