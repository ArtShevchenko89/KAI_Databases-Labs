CREATE DATABASE HospitalDB;
GO
USE HospitalDB;
GO

CREATE TABLE Specializations (
    specialization_id INT NOT NULL,
    name VARCHAR(50),
    description VARCHAR(100)
);

CREATE TABLE Doctors (
    doctor_id INT NOT NULL,
    specialization_id INT NOT NULL,
    full_name VARCHAR(100)
);

CREATE TABLE Patients (
    patient_id INT NOT NULL,
    full_name VARCHAR(100),
    birth_date SMALLDATETIME
);

CREATE TABLE Appointments (
    appointment_id INT NOT NULL,
    patient_id INT NOT NULL,
    doctor_id INT NOT NULL,
    appointment_date SMALLDATETIME
);
GO

ALTER TABLE Specializations ADD CONSTRAINT pk_specializations PRIMARY KEY NONCLUSTERED (specialization_id);
ALTER TABLE Doctors ADD CONSTRAINT pk_doctors PRIMARY KEY NONCLUSTERED (doctor_id);
ALTER TABLE Patients ADD CONSTRAINT pk_patients PRIMARY KEY NONCLUSTERED (patient_id);
ALTER TABLE Appointments ADD CONSTRAINT pk_appointments PRIMARY KEY NONCLUSTERED (appointment_id);
GO

ALTER TABLE Doctors ADD CONSTRAINT fk_doctors_specializations
    FOREIGN KEY (specialization_id) REFERENCES Specializations(specialization_id);

ALTER TABLE Appointments ADD CONSTRAINT fk_appointments_patients
    FOREIGN KEY (patient_id) REFERENCES Patients(patient_id);

ALTER TABLE Appointments ADD CONSTRAINT fk_appointments_doctors
    FOREIGN KEY (doctor_id) REFERENCES Doctors(doctor_id);
GO

CREATE INDEX idx_spec_name ON Specializations (name);
CREATE INDEX idx_patient_name ON Patients (full_name);
CREATE CLUSTERED INDEX cl_appointment_date ON Appointments (appointment_date);
GO

INSERT INTO Specializations VALUES (1, 'Therapy', 'General medicine');
INSERT INTO Specializations VALUES (2, 'Surgery', 'Operative interventions');

INSERT INTO Doctors VALUES (1, 1, 'John Doe');
INSERT INTO Doctors VALUES (2, 2, 'Jane Smith');

INSERT INTO Patients VALUES (1, 'Alice Brown', '1995-08-14');
INSERT INTO Patients VALUES (2, 'Bob Wilson', '1988-11-22');

INSERT INTO Appointments VALUES (1, 1, 1, '2023-11-01 10:00:00');
INSERT INTO Appointments VALUES (2, 2, 2, '2023-11-01 11:30:00');
GO