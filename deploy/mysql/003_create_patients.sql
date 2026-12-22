USE hospital_patient;

CREATE TABLE IF NOT EXISTS patients (
    id varchar(36) NOT NULL PRIMARY KEY,
    identity_no_hash char(64) NOT NULL,
    identity_no_masked varchar(24) NOT NULL,
    patient_name varchar(80) NULL,
    gender tinyint NOT NULL,
    birth_date date NOT NULL,
    created_at_utc datetime(6) NOT NULL,
    updated_at_utc datetime(6) NOT NULL,
    UNIQUE KEY ux_patients_identity_no_hash (identity_no_hash),
    KEY ix_patients_patient_name (patient_name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Existing appointments are retained. Their old local_* patient_id values cannot
-- be safely mapped to identity-based patient records without verified identity data.
