-- Doldam Hospital Management System (Small PostgreSQL Schema)

CREATE TABLE IF NOT EXISTS Users (
    UserID SERIAL PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(100) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Role VARCHAR(30) NOT NULL DEFAULT 'Admin'
);

CREATE TABLE IF NOT EXISTS Doctors (
    DoctorID SERIAL PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Specialization VARCHAR(80) NOT NULL,
    Phone VARCHAR(30) NOT NULL,
    RoomNumber VARCHAR(30) DEFAULT '101',
    IsAvailable BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS Patients (
    PatientID SERIAL PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Age INT NOT NULL,
    Gender VARCHAR(15) NOT NULL DEFAULT 'Male',
    Phone VARCHAR(30) NOT NULL,
    Diagnosis VARCHAR(200) DEFAULT '',
    Status VARCHAR(30) NOT NULL DEFAULT 'Active',
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS Appointments (
    AppointmentID SERIAL PRIMARY KEY,
    PatientID INT NOT NULL REFERENCES Patients(PatientID) ON DELETE CASCADE,
    DoctorID INT NOT NULL REFERENCES Doctors(DoctorID) ON DELETE CASCADE,
    AppointmentDate TIMESTAMP NOT NULL,
    Reason VARCHAR(200) DEFAULT '',
    Status VARCHAR(30) NOT NULL DEFAULT 'Scheduled'
);

-- Seed default users (password for all: doldam123)
INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES
    ('admin', 'doldam123', 'Hospital Administrator', 'Admin'),
    ('doctor', 'doldam123', 'Dr. Kim Sa-bu', 'Doctor'),
    ('reception', 'doldam123', 'Front Desk Staff', 'Receptionist')
ON CONFLICT (Username) DO NOTHING;

-- Seed sample doctors
INSERT INTO Doctors (FullName, Specialization, Phone, RoomNumber, IsAvailable)
SELECT * FROM (VALUES
    ('Dr. Kim Sa-bu', 'General Surgery', '010-1111-0001', 'OR-1', TRUE),
    ('Dr. Seo Woo-jin', 'Trauma Surgery', '010-1111-0002', '104', TRUE),
    ('Dr. Cha Eun-jae', 'Cardiothoracic', '010-1111-0003', '203', TRUE),
    ('Dr. Yoon Ah-reum', 'Emergency Medicine', '010-1111-0004', '106', TRUE)
) AS v(FullName, Specialization, Phone, RoomNumber, IsAvailable)
WHERE NOT EXISTS (SELECT 1 FROM Doctors);

-- Seed sample patients
INSERT INTO Patients (FullName, Age, Gender, Phone, Diagnosis, Status)
SELECT * FROM (VALUES
    ('Park Min-ho', 34, 'Male', '010-5555-1001', 'Fractured clavicle', 'Active'),
    ('Lee Ji-yeon', 28, 'Female', '010-5555-1002', 'Acute appendicitis', 'Active'),
    ('Choi Hyun-woo', 52, 'Male', '010-5555-1003', 'Hypertension follow-up', 'Discharged')
) AS v(FullName, Age, Gender, Phone, Diagnosis, Status)
WHERE NOT EXISTS (SELECT 1 FROM Patients);

-- Seed sample appointments
INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, Reason, Status)
SELECT 1, 2, CURRENT_TIMESTAMP + INTERVAL '2 hours', 'Post-op checkup', 'Scheduled'
WHERE NOT EXISTS (SELECT 1 FROM Appointments)
  AND EXISTS (SELECT 1 FROM Patients WHERE PatientID = 1)
  AND EXISTS (SELECT 1 FROM Doctors WHERE DoctorID = 2);
