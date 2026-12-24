USE hospital_patient;

CREATE TABLE IF NOT EXISTS patients (
    id varchar(36) NOT NULL PRIMARY KEY,
    phone_number varchar(20) NOT NULL,
    patient_name varchar(80) NULL,
    created_at_utc datetime(6) NOT NULL,
    updated_at_utc datetime(6) NOT NULL,
    is_active tinyint(1) NOT NULL DEFAULT 1,
    UNIQUE KEY ux_patients_phone_number (phone_number),
    KEY ix_patients_patient_name (patient_name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Historical appointment rows and their patient_id values are deliberately retained.
