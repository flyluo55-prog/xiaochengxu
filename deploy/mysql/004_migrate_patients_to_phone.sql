USE hospital_patient;

-- One-time migration from the previous identity-number patient schema.
-- Existing patient rows, patient IDs, and appointments are retained.
ALTER TABLE patients
    ADD COLUMN phone_number varchar(20) NULL AFTER id,
    ADD COLUMN is_active tinyint(1) NOT NULL DEFAULT 1 AFTER updated_at_utc;

ALTER TABLE patients
    DROP INDEX ux_patients_identity_no_hash,
    DROP COLUMN identity_no_hash,
    DROP COLUMN identity_no_masked,
    DROP COLUMN gender,
    DROP COLUMN birth_date;

ALTER TABLE patients
    ADD UNIQUE KEY ux_patients_phone_number (phone_number);

-- Existing patient records have no verified phone number. Their IDs remain
-- intact for historical appointment references; they cannot be phone-login
-- accounts until a trusted workflow assigns a phone number.
