-- ============================================================================
-- DOLDAM HOSPITAL MANAGEMENT SYSTEM (돌담병원 정보시스템)
-- PostgreSQL Database Initialization Script (Docker & Production)
-- Database Name: doldam_hospital_db
-- Standard: PostgreSQL 14 / 15 / 16 / 17
-- ============================================================================

-- Clean up public schema if needed (optional)
-- DROP SCHEMA public CASCADE;
-- CREATE SCHEMA public;

-- Enable UUID extension if needed
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- ============================================================================
-- 1. ROLES TABLE (Role-Based Access Control)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Roles (
    RoleID SERIAL PRIMARY KEY,
    RoleName VARCHAR(50) NOT NULL UNIQUE,
    Description VARCHAR(255),
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================================
-- 2. DEPARTMENTS TABLE (14 Core Hospital Departments)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Departments (
    DepartmentID SERIAL PRIMARY KEY,
    DepartmentName VARCHAR(100) NOT NULL UNIQUE,
    Code VARCHAR(10) NOT NULL UNIQUE,
    Description VARCHAR(255),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================================
-- 3. POSITIONS TABLE (Staff Medical & Admin Titles)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Positions (
    PositionID SERIAL PRIMARY KEY,
    Title VARCHAR(100) NOT NULL UNIQUE,
    Category VARCHAR(50) NOT NULL CHECK (Category IN ('Doctor', 'Nurse', 'Administration', 'Support', 'Pharmacy', 'Laboratory', 'Radiology')),
    Description VARCHAR(255)
);

-- ============================================================================
-- 4. EMPLOYEES TABLE (Staff Directory across all Seasons)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Employees (
    EmployeeID SERIAL PRIMARY KEY,
    EmployeeCode VARCHAR(20) NOT NULL UNIQUE,
    FullName VARCHAR(100) NOT NULL,
    KoreanName VARCHAR(100),
    Gender VARCHAR(10) NOT NULL CHECK (Gender IN ('Male', 'Female', 'Other')),
    DepartmentID INT NOT NULL REFERENCES Departments(DepartmentID) ON DELETE RESTRICT,
    PositionID INT NOT NULL REFERENCES Positions(PositionID) ON DELETE RESTRICT,
    PhoneNumber VARCHAR(20) NOT NULL,
    Email VARCHAR(100),
    OfficeLocation VARCHAR(100),
    EmploymentStatus VARCHAR(20) NOT NULL DEFAULT 'Active' 
        CHECK (EmploymentStatus IN ('Active', 'On Leave', 'Resigned', 'Retired', 'Deceased')),
    HireDate DATE NOT NULL,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX IF NOT EXISTS IX_Employees_Department ON Employees(DepartmentID);
CREATE INDEX IF NOT EXISTS IX_Employees_Position ON Employees(PositionID);

-- ============================================================================
-- 5. EMPLOYEE SEASONS TABLE (Track Seasons 1, 2, 3 without duplicate records)
-- ============================================================================
CREATE TABLE IF NOT EXISTS EmployeeSeasons (
    EmployeeSeasonID SERIAL PRIMARY KEY,
    EmployeeID INT NOT NULL REFERENCES Employees(EmployeeID) ON DELETE CASCADE,
    SeasonNumber INT NOT NULL CHECK (SeasonNumber IN (1, 2, 3)),
    RoleDescription VARCHAR(255),
    CONSTRAINT UQ_Employee_Season UNIQUE (EmployeeID, SeasonNumber)
);

CREATE INDEX IF NOT EXISTS IX_EmployeeSeasons_Season ON EmployeeSeasons(SeasonNumber);

-- ============================================================================
-- 6. USERS TABLE (System Authentication & Credentials)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Users (
    UserID SERIAL PRIMARY KEY,
    EmployeeID INT REFERENCES Employees(EmployeeID) ON DELETE SET NULL,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(255) NOT NULL,
    PasswordHash VARCHAR(255),
    PasswordSalt VARCHAR(255),
    FullName VARCHAR(100),
    Role VARCHAR(50) NOT NULL DEFAULT 'Doctor',
    RoleID INT REFERENCES Roles(RoleID) ON DELETE SET NULL,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    LastLoginDate TIMESTAMP,
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX IF NOT EXISTS IX_Users_Username ON Users(Username);
CREATE INDEX IF NOT EXISTS IX_Users_Role ON Users(Role);

-- ============================================================================
-- 7. DOCTORS TABLE (Active Specialist Viewport & Profile)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Doctors (
    DoctorID SERIAL PRIMARY KEY,
    EmployeeID INT REFERENCES Employees(EmployeeID) ON DELETE SET NULL,
    FullName VARCHAR(100) NOT NULL,
    KoreanName VARCHAR(100),
    Gender VARCHAR(10) NOT NULL DEFAULT 'Male',
    Specialization VARCHAR(50) NOT NULL DEFAULT 'General',
    PhoneNumber VARCHAR(20),
    Email VARCHAR(100),
    RoomNumber VARCHAR(50),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    IsAvailable BOOLEAN NOT NULL DEFAULT TRUE,
    Season VARCHAR(50),
    PhotoPath VARCHAR(255),
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX IF NOT EXISTS IX_Doctors_Specialization ON Doctors(Specialization);

-- ============================================================================
-- 8. PATIENTS TABLE (Master Patient Index)
-- ==========================================
CREATE TABLE IF NOT EXISTS Patients (
    PatientID SERIAL PRIMARY KEY,
    PatientCode VARCHAR(20),
    FullName VARCHAR(100) NOT NULL,
    Age INT NOT NULL DEFAULT 0,
    Disease VARCHAR(255),
    Gender VARCHAR(10) DEFAULT 'Male',
    DateOfBirth DATE,
    PhoneNumber VARCHAR(20),
    BloodGroup VARCHAR(10),
    Address VARCHAR(255),
    EmergencyContactName VARCHAR(100),
    EmergencyContactPhone VARCHAR(20),
    Status VARCHAR(50) NOT NULL DEFAULT 'Registered',
    IsDischarged BOOLEAN NOT NULL DEFAULT FALSE,
    RoomNumber INT,
    BillAmount NUMERIC(12,2) NOT NULL DEFAULT 0.0,
    AssignedDoctorID INT REFERENCES Doctors(DoctorID) ON DELETE SET NULL,
    RegisteredDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX IF NOT EXISTS IX_Patients_FullName ON Patients(FullName);
CREATE INDEX IF NOT EXISTS IX_Patients_Status ON Patients(Status);
CREATE INDEX IF NOT EXISTS IX_Patients_Discharged ON Patients(IsDischarged);

-- ============================================================================
-- 9. ROOMS TABLE (Wards, ICU, Operating Rooms, Trauma Bays)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Rooms (
    RoomID SERIAL PRIMARY KEY,
    RoomNumber INT NOT NULL UNIQUE,
    DepartmentID INT REFERENCES Departments(DepartmentID) ON DELETE SET NULL,
    RoomType VARCHAR(50) NOT NULL DEFAULT 'General Ward',
    TotalBeds INT NOT NULL DEFAULT 1,
    FloorNumber INT NOT NULL DEFAULT 1,
    IsAvailable BOOLEAN NOT NULL DEFAULT TRUE,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE
);

-- ============================================================================
-- 10. BEDS TABLE (Bed Tracking & Availability)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Beds (
    BedID SERIAL PRIMARY KEY,
    RoomID INT NOT NULL REFERENCES Rooms(RoomID) ON DELETE CASCADE,
    BedNumber VARCHAR(20) NOT NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Available' 
        CHECK (Status IN ('Available', 'Occupied', 'Maintenance', 'Reserved')),
    CurrentPatientID INT REFERENCES Patients(PatientID) ON DELETE SET NULL,
    CONSTRAINT UQ_Room_Bed UNIQUE (RoomID, BedNumber)
);

CREATE INDEX IF NOT EXISTS IX_Beds_Status ON Beds(Status);

-- ============================================================================
-- 11. APPOINTMENTS TABLE (Outpatient & Specialist Consultations)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Appointments (
    AppointmentID SERIAL PRIMARY KEY,
    AppointmentCode VARCHAR(20),
    PatientID INT NOT NULL REFERENCES Patients(PatientID) ON DELETE CASCADE,
    DoctorID INT NOT NULL REFERENCES Doctors(DoctorID) ON DELETE RESTRICT,
    DepartmentID INT REFERENCES Departments(DepartmentID) ON DELETE SET NULL,
    AppointmentDateTime TIMESTAMP NOT NULL,
    Status VARCHAR(50) NOT NULL DEFAULT 'Scheduled' 
        CHECK (Status IN ('Scheduled', 'In Progress', 'Completed', 'Cancelled', 'No Show')),
    Reason VARCHAR(255),
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX IF NOT EXISTS IX_Appointments_DoctorTime ON Appointments(DoctorID, AppointmentDateTime);
CREATE INDEX IF NOT EXISTS IX_Appointments_Patient ON Appointments(PatientID);

-- ============================================================================
-- 12. EMERGENCY CASES TABLE (Trauma Center & ER Triage)
-- ============================================================================
CREATE TABLE IF NOT EXISTS EmergencyCases (
    EmergencyID SERIAL PRIMARY KEY,
    CaseNumber VARCHAR(20) NOT NULL UNIQUE,
    PatientID INT NOT NULL REFERENCES Patients(PatientID) ON DELETE CASCADE,
    LeadDoctorID INT NOT NULL REFERENCES Employees(EmployeeID),
    AssignedNurseID INT REFERENCES Employees(EmployeeID),
    TriageLevel VARCHAR(50) NOT NULL,
    ArrivalTime TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Status VARCHAR(50) NOT NULL DEFAULT 'Under Treatment',
    TransferFacility VARCHAR(150),
    ChiefComplaint TEXT NOT NULL,
    InitialVitals VARCHAR(255)
);

CREATE INDEX IF NOT EXISTS IX_Emergency_Status ON EmergencyCases(Status);

-- ============================================================================
-- 13. ADMISSIONS TABLE (Inpatient Hospitalization)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Admissions (
    AdmissionID SERIAL PRIMARY KEY,
    AdmissionCode VARCHAR(20) NOT NULL UNIQUE,
    PatientID INT NOT NULL REFERENCES Patients(PatientID) ON DELETE CASCADE,
    BedID INT NOT NULL REFERENCES Beds(BedID),
    AttendingDoctorID INT NOT NULL REFERENCES Employees(EmployeeID),
    AdmissionDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    AdmissionReason TEXT NOT NULL,
    Status VARCHAR(50) NOT NULL DEFAULT 'Admitted'
);

-- ============================================================================
-- 14. DISCHARGES TABLE (Discharge Summaries & Bed Release)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Discharges (
    DischargeID SERIAL PRIMARY KEY,
    AdmissionID INT NOT NULL UNIQUE REFERENCES Admissions(AdmissionID),
    PatientID INT NOT NULL REFERENCES Patients(PatientID),
    DischargingDoctorID INT NOT NULL REFERENCES Employees(EmployeeID),
    DischargeDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DischargeSummary TEXT NOT NULL,
    DischargeCondition VARCHAR(50) NOT NULL,
    FollowUpInstructions TEXT
);

-- ============================================================================
-- 15. MEDICAL RECORDS TABLE (EMR Clinical Documentation)
-- ============================================================================
CREATE TABLE IF NOT EXISTS MedicalRecords (
    RecordID SERIAL PRIMARY KEY,
    RecordCode VARCHAR(20),
    PatientID INT NOT NULL REFERENCES Patients(PatientID) ON DELETE CASCADE,
    DoctorID INT NOT NULL REFERENCES Doctors(DoctorID) ON DELETE RESTRICT,
    RecordDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ChiefComplaint TEXT,
    Symptoms TEXT,
    AssessmentNotes TEXT,
    TreatmentPlan TEXT,
    Treatment TEXT,
    Prescription TEXT,
    Diagnosis TEXT
);

CREATE INDEX IF NOT EXISTS IX_MedicalRecords_Patient ON MedicalRecords(PatientID);

-- ============================================================================
-- 16. DIAGNOSES TABLE (Clinical Diagnoses & ICD-10 Classification)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Diagnoses (
    DiagnosisID SERIAL PRIMARY KEY,
    RecordID INT NOT NULL REFERENCES MedicalRecords(RecordID) ON DELETE CASCADE,
    ICD10Code VARCHAR(20),
    DiagnosisDescription TEXT NOT NULL,
    DiagnosisType VARCHAR(50) NOT NULL DEFAULT 'Primary',
    DiagnosedDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================================
-- 17. MEDICINES TABLE (Pharmacy Inventory & Drug Formulary)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Medicines (
    MedicineID SERIAL PRIMARY KEY,
    MedicineCode VARCHAR(20) NOT NULL UNIQUE,
    BrandName VARCHAR(100) NOT NULL,
    GenericName VARCHAR(100) NOT NULL,
    Category VARCHAR(50) NOT NULL,
    DosageForm VARCHAR(50) NOT NULL,
    Strength VARCHAR(50) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    ReorderLevel INT NOT NULL DEFAULT 10 CHECK (ReorderLevel >= 0),
    UnitPrice NUMERIC(12,2) NOT NULL DEFAULT 0.0 CHECK (UnitPrice >= 0),
    ExpiryDate DATE NOT NULL,
    Manufacturer VARCHAR(100),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================================
-- 18. INVENTORY TRANSACTIONS TABLE (Stock Movements & Dispensing)
-- ============================================================================
CREATE TABLE IF NOT EXISTS InventoryTransactions (
    TransactionID SERIAL PRIMARY KEY,
    MedicineID INT NOT NULL REFERENCES Medicines(MedicineID),
    TransactionType VARCHAR(50) NOT NULL,
    Quantity INT NOT NULL,
    TransactionDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    HandledByUserID INT REFERENCES Users(UserID),
    ReferenceNumber VARCHAR(50),
    Remarks VARCHAR(255)
);

-- ============================================================================
-- 19. PRESCRIPTIONS TABLE (Physician Orders & Drug Dispensing)
-- ============================================================================
CREATE TABLE IF NOT EXISTS Prescriptions (
    PrescriptionID SERIAL PRIMARY KEY,
    RecordID INT NOT NULL REFERENCES MedicalRecords(RecordID) ON DELETE CASCADE,
    MedicineID INT NOT NULL REFERENCES Medicines(MedicineID),
    Dosage VARCHAR(100) NOT NULL,
    Frequency VARCHAR(50) NOT NULL,
    DurationDays INT NOT NULL CHECK (DurationDays > 0),
    QuantityPrescribed INT NOT NULL CHECK (QuantityPrescribed > 0),
    Instructions VARCHAR(255),
    IsDispensed BOOLEAN NOT NULL DEFAULT FALSE,
    DispensedDate TIMESTAMP
);

-- ============================================================================
-- 20. LAB REQUESTS & RESULTS TABLES
-- ============================================================================
CREATE TABLE IF NOT EXISTS LabRequests (
    RequestID SERIAL PRIMARY KEY,
    RequestCode VARCHAR(20) NOT NULL UNIQUE,
    PatientID INT NOT NULL REFERENCES Patients(PatientID) ON DELETE CASCADE,
    DoctorID INT NOT NULL REFERENCES Doctors(DoctorID),
    DepartmentID INT REFERENCES Departments(DepartmentID),
    TestType VARCHAR(100) NOT NULL,
    Priority VARCHAR(50) NOT NULL DEFAULT 'Routine',
    ClinicalNotes TEXT,
    Status VARCHAR(50) NOT NULL DEFAULT 'Pending',
    RequestedDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS LabResults (
    ResultID SERIAL PRIMARY KEY,
    RequestID INT NOT NULL UNIQUE REFERENCES LabRequests(RequestID) ON DELETE CASCADE,
    PerformedByUserID INT REFERENCES Users(UserID),
    ResultDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TestFindings TEXT NOT NULL,
    NormalRange VARCHAR(100),
    Status VARCHAR(50) NOT NULL DEFAULT 'Normal',
    PathologistRemarks TEXT
);

-- ============================================================================
-- 21. STAFF SCHEDULES & LEAVE REQUESTS
-- ============================================================================
CREATE TABLE IF NOT EXISTS StaffSchedules (
    ScheduleID SERIAL PRIMARY KEY,
    EmployeeID INT NOT NULL REFERENCES Employees(EmployeeID) ON DELETE CASCADE,
    DepartmentID INT REFERENCES Departments(DepartmentID),
    ShiftType VARCHAR(50) NOT NULL,
    ScheduleDate DATE NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    Status VARCHAR(50) NOT NULL DEFAULT 'Scheduled'
);

CREATE TABLE IF NOT EXISTS LeaveRequests (
    LeaveID SERIAL PRIMARY KEY,
    EmployeeID INT NOT NULL REFERENCES Employees(EmployeeID) ON DELETE CASCADE,
    LeaveType VARCHAR(50) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    Reason TEXT NOT NULL,
    Status VARCHAR(50) NOT NULL DEFAULT 'Pending',
    ApprovedByUserID INT REFERENCES Users(UserID),
    AppliedDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================================
-- 22. AUDIT LOGS & SETTINGS TABLES
-- ============================================================================
CREATE TABLE IF NOT EXISTS AuditLogs (
    LogID SERIAL PRIMARY KEY,
    UserID INT REFERENCES Users(UserID) ON DELETE SET NULL,
    Action VARCHAR(100) NOT NULL,
    Module VARCHAR(50) NOT NULL,
    RecordID INT,
    OldValues TEXT,
    NewValues TEXT,
    IPAddress VARCHAR(50),
    Timestamp TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS HospitalSettings (
    SettingKey VARCHAR(50) PRIMARY KEY,
    SettingValue TEXT NOT NULL,
    Description VARCHAR(255)
);

-- ============================================================================
-- SEED DATA: 1. ROLES
-- ============================================================================
INSERT INTO Roles (RoleName, Description) VALUES
('Administrator', 'Full system access and security administration'),
('Doctor', 'Physician and surgeon access to clinical, emergency, and EMR records'),
('Nurse', 'Nursing station access, vitals, bed monitoring, and emergency triage'),
('Receptionist', 'Patient registration, appointment scheduling, and front desk check-in'),
('Manager', 'Hospital leadership, department reporting, and staff scheduling')
ON CONFLICT (RoleName) DO NOTHING;

-- ============================================================================
-- SEED DATA: 2. DEPARTMENTS (14 Official Doldam Departments)
-- ============================================================================
INSERT INTO Departments (DepartmentName, Code, Description) VALUES
('General Surgery', 'GS', 'Abdominal, trauma, and laparoscopic surgical interventions'),
('Emergency Medicine', 'EM', '24/7 emergency medical evaluation and rapid triage'),
('Orthopedic Surgery', 'OS', 'Musculoskeletal, bone, joint, and fracture surgeries'),
('Cardiothoracic Surgery', 'CS', 'Heart, lung, thoracic cavity, and vascular surgical operations'),
('Anesthesiology', 'ANES', 'Surgical anesthesia, pain management, and critical airway management'),
('Nursing', 'NURS', 'General and specialized patient nursing care services'),
('Emergency Room', 'ER', 'Doldam acute emergency care unit and rapid resuscitation'),
('Intensive Care Unit', 'ICU', 'Critical care monitoring and advanced organ life support'),
('Pharmacy', 'PHARM', 'Inpatient and outpatient prescription compounding and drug formulary'),
('Laboratory', 'LAB', 'Clinical pathology, hematology, biochemistry, and blood bank'),
('Radiology', 'RAD', 'Diagnostic imaging, X-ray, CT scan, and ultrasonography'),
('Administration', 'ADMIN', 'Hospital operations, finance, admissions, and compliance'),
('Hospital Management', 'MGMT', 'Executive directorship, regional trauma governance, and leadership'),
('Cafeteria', 'CAFE', 'Staff and visitor dining and dietary services')
ON CONFLICT (DepartmentName) DO NOTHING;

-- ============================================================================
-- SEED DATA: 3. POSITIONS
-- ============================================================================
INSERT INTO Positions (Title, Category, Description) VALUES
('Chief Surgeon & Medical Director', 'Doctor', 'Master surgeon leading surgical operations and medical quality'),
('Trauma Center Director', 'Doctor', 'Executive lead of the Doldam Regional Trauma Center'),
('Hospital Director / President', 'Administration', 'Executive head of hospital operations and administration'),
('Chief of Emergency Medicine', 'Doctor', 'Senior physician in charge of the emergency department'),
('Senior Attending Surgeon', 'Doctor', 'Fully certified surgeon with independent operative privileges'),
('Cardiothoracic Surgery Specialist', 'Doctor', 'Specialist in cardiothoracic and cardiovascular surgery'),
('Orthopedic Surgery Specialist', 'Doctor', 'Specialist in orthopedic joint and bone reconstruction'),
('Chief Anesthesiologist', 'Doctor', 'Senior physician managing perioperative anesthesia and pain care'),
('Anesthesiology Professor', 'Doctor', 'Critical care and anesthesia specialist physician'),
('Specialist Physician', 'Doctor', 'Board-certified clinical specialist'),
('Fellow Surgeon', 'Doctor', 'Subspecialty surgical fellow'),
('Resident Physician', 'Doctor', 'Physician in specialized residency training'),
('Chief Head Nurse', 'Nurse', 'Director of nursing care and nursing staff coordinator'),
('Senior Staff Nurse', 'Nurse', 'Experienced emergency and surgical ward nurse'),
('Staff Nurse', 'Nurse', 'Registered nurse providing inpatient care'),
('Chief Administrative Officer', 'Administration', 'General manager of hospital affairs and logistics'),
('Senior Pharmacist', 'Pharmacy', 'Head of hospital pharmacy and pharmaceutical supply'),
('Senior Radiologic Technologist', 'Radiology', 'Imaging specialist operating X-ray and CT modalities'),
('Medical Laboratory Scientist', 'Laboratory', 'Pathology technologist analyzing clinical specimens'),
('Medical Receptionist', 'Administration', 'Front-desk patient check-in and records coordinator')
ON CONFLICT (Title) DO NOTHING;

-- ============================================================================
-- SEED DATA: 4. EMPLOYEES & 5. EMPLOYEE SEASONS (ALL THREE SEASONS)
-- ============================================================================
DO $$
DECLARE
    dept_gs INT; dept_em INT; dept_os INT; dept_cs INT; dept_anes INT;
    dept_nurs INT; dept_admin INT; dept_mgmt INT; dept_pharm INT; dept_lab INT; dept_rad INT;

    pos_chief_surg INT; pos_trauma_dir INT; pos_hosp_dir INT; pos_er_chief INT;
    pos_senior_surg INT; pos_cs_spec INT; pos_ortho_spec INT; pos_chief_anes INT;
    pos_anes_prof INT; pos_spec_phys INT; pos_fellow INT; pos_resident INT;
    pos_head_nurse INT; pos_senior_nurse INT; pos_staff_nurse INT; pos_admin_chief INT;
    pos_pharm INT; pos_rad INT; pos_lab INT; pos_recep INT;

    emp_id INT;
BEGIN
    SELECT DepartmentID INTO dept_gs FROM Departments WHERE Code = 'GS';
    SELECT DepartmentID INTO dept_em FROM Departments WHERE Code = 'EM';
    SELECT DepartmentID INTO dept_os FROM Departments WHERE Code = 'OS';
    SELECT DepartmentID INTO dept_cs FROM Departments WHERE Code = 'CS';
    SELECT DepartmentID INTO dept_anes FROM Departments WHERE Code = 'ANES';
    SELECT DepartmentID INTO dept_nurs FROM Departments WHERE Code = 'NURS';
    SELECT DepartmentID INTO dept_admin FROM Departments WHERE Code = 'ADMIN';
    SELECT DepartmentID INTO dept_mgmt FROM Departments WHERE Code = 'MGMT';
    SELECT DepartmentID INTO dept_pharm FROM Departments WHERE Code = 'PHARM';
    SELECT DepartmentID INTO dept_lab FROM Departments WHERE Code = 'LAB';
    SELECT DepartmentID INTO dept_rad FROM Departments WHERE Code = 'RAD';

    SELECT PositionID INTO pos_chief_surg FROM Positions WHERE Title = 'Chief Surgeon & Medical Director';
    SELECT PositionID INTO pos_trauma_dir FROM Positions WHERE Title = 'Trauma Center Director';
    SELECT PositionID INTO pos_hosp_dir FROM Positions WHERE Title = 'Hospital Director / President';
    SELECT PositionID INTO pos_er_chief FROM Positions WHERE Title = 'Chief of Emergency Medicine';
    SELECT PositionID INTO pos_senior_surg FROM Positions WHERE Title = 'Senior Attending Surgeon';
    SELECT PositionID INTO pos_cs_spec FROM Positions WHERE Title = 'Cardiothoracic Surgery Specialist';
    SELECT PositionID INTO pos_ortho_spec FROM Positions WHERE Title = 'Orthopedic Surgery Specialist';
    SELECT PositionID INTO pos_chief_anes FROM Positions WHERE Title = 'Chief Anesthesiologist';
    SELECT PositionID INTO pos_anes_prof FROM Positions WHERE Title = 'Anesthesiology Professor';
    SELECT PositionID INTO pos_spec_phys FROM Positions WHERE Title = 'Specialist Physician';
    SELECT PositionID INTO pos_fellow FROM Positions WHERE Title = 'Fellow Surgeon';
    SELECT PositionID INTO pos_resident FROM Positions WHERE Title = 'Resident Physician';
    SELECT PositionID INTO pos_head_nurse FROM Positions WHERE Title = 'Chief Head Nurse';
    SELECT PositionID INTO pos_senior_nurse FROM Positions WHERE Title = 'Senior Staff Nurse';
    SELECT PositionID INTO pos_staff_nurse FROM Positions WHERE Title = 'Staff Nurse';
    SELECT PositionID INTO pos_admin_chief FROM Positions WHERE Title = 'Chief Administrative Officer';
    SELECT PositionID INTO pos_pharm FROM Positions WHERE Title = 'Senior Pharmacist';
    SELECT PositionID INTO pos_rad FROM Positions WHERE Title = 'Senior Radiologic Technologist';
    SELECT PositionID INTO pos_lab FROM Positions WHERE Title = 'Medical Laboratory Scientist';
    SELECT PositionID INTO pos_recep FROM Positions WHERE Title = 'Medical Receptionist';

    -- Kim Sa-bu
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-DOC-001') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-DOC-001', 'Kim Sa-bu', '김사부 (부용주)', 'Male', dept_gs, pos_chief_surg, '+82 33-560-0001', 'kimsabu@doldam.kr', 'Surgery Suite 1 / Chief Office', 'Active', '2016-01-01')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 1, 'Chief Surgeon & Doldam Pillar'), (emp_id, 2, 'Medical Director'), (emp_id, 3, 'Founder of Trauma Center');
    END IF;

    -- Kang Dong-joo
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-DOC-002') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-DOC-002', 'Kang Dong-joo', '강동주', 'Male', dept_gs, pos_trauma_dir, '+82 33-560-0002', 'kang.dongjoo@doldam.kr', 'Regional Trauma Director Office', 'Active', '2016-10-15')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 1, 'GS Resident & Fellow'), (emp_id, 3, 'Acting Director of Trauma Center');
    END IF;

    -- Yoon Seo-jung
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-DOC-003') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-DOC-003', 'Yoon Seo-jung', '윤서정', 'Female', dept_cs, pos_cs_spec, '+82 33-560-0003', 'yoon.seojung@doldam.kr', 'ER Fast Track Office 102', 'Active', '2016-09-01')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 1, 'CS & ER Fellow (Crazy Whale)'), (emp_id, 3, 'Guest CS Specialist');
    END IF;

    -- Seo Woo-jin
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-DOC-004') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-DOC-004', 'Seo Woo-jin', '서우진', 'Male', dept_gs, pos_senior_surg, '+82 33-560-0004', 'seo.woojin@doldam.kr', 'Surgery Suite 104', 'Active', '2020-01-05')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 2, 'GS Fellow'), (emp_id, 3, 'Senior Trauma Surgeon');
    END IF;

    -- Cha Eun-jae
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-DOC-005') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-DOC-005', 'Cha Eun-jae', '차은재', 'Female', dept_cs, pos_cs_spec, '+82 33-560-0005', 'cha.eunjae@doldam.kr', 'Cardiothoracic Clinic 203', 'Active', '2020-01-05')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 2, 'CS Fellow'), (emp_id, 3, 'Specialist CS Surgeon');
    END IF;

    -- Park Min-guk
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-DOC-006') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-DOC-006', 'Park Min-guk', '박민국', 'Male', dept_mgmt, pos_hosp_dir, '+82 33-560-0006', 'park.minguk@doldam.kr', 'Executive Director Suite 401', 'Active', '2020-02-01')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 2, 'Appointed Hospital Director'), (emp_id, 3, 'Hospital President & Trauma Co-Lead');
    END IF;

    -- Bae Moon-jung
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-DOC-007') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-DOC-007', 'Bae Moon-jung', '배문정', 'Male', dept_os, pos_ortho_spec, '+82 33-560-0007', 'bae.moonjung@doldam.kr', 'Orthopedic Clinic 301', 'Active', '2020-01-10')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 2, 'Orthopedic Specialist (Dr. Bones)'), (emp_id, 3, 'Senior Orthopedic Surgeon');
    END IF;

    -- Yoon Ah-reum
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-DOC-008') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-DOC-008', 'Yoon Ah-reum', '윤아름', 'Female', dept_em, pos_spec_phys, '+82 33-560-0008', 'yoon.ahreum@doldam.kr', 'ER Observation Room 106', 'Active', '2020-01-12')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 2, 'EM Resident'), (emp_id, 3, 'EM Specialist');
    END IF;

    -- Oh Myung-sim
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-NUR-001') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-NUR-001', 'Oh Myung-sim', '오명심', 'Female', dept_nurs, pos_head_nurse, '+82 33-560-0020', 'oh.myungsim@doldam.kr', 'Head Nurse Station', 'Active', '2016-01-01')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 1, 'Chief Head Nurse'), (emp_id, 2, 'Chief Head Nurse'), (emp_id, 3, 'Director of Nursing');
    END IF;

    -- Park Eun-tak
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-NUR-002') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-NUR-002', 'Park Eun-tak', '박은탁', 'Male', dept_nurs, pos_senior_nurse, '+82 33-560-0021', 'park.euntak@doldam.kr', 'OR Prep & ER Station', 'Active', '2016-02-15')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 1, 'OR & ER Nurse'), (emp_id, 2, 'Senior Staff Nurse'), (emp_id, 3, 'Senior Trauma Nurse');
    END IF;

    -- Jang Gi-tae
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-ADM-002') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-ADM-002', 'Jang Gi-tae', '장기태', 'Male', dept_admin, pos_admin_chief, '+82 33-560-0031', 'jang.gitae@doldam.kr', 'Administration Office 100', 'Active', '2016-01-01')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 1, 'Chief Admin Officer'), (emp_id, 2, 'Chief Admin Officer'), (emp_id, 3, 'Chief Admin Officer & Trauma Admin');
    END IF;

    -- Lee Jung-ah
    IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'EMP-REC-001') THEN
        INSERT INTO Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
        VALUES ('EMP-REC-001', 'Lee Jung-ah', '이정아', 'Female', dept_admin, pos_recep, '+82 33-560-0044', 'reception@doldam.kr', 'Main Admissions Lobby', 'Active', '2020-03-01')
        RETURNING EmployeeID INTO emp_id;
        INSERT INTO EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription) VALUES (emp_id, 2, 'Medical Receptionist'), (emp_id, 3, 'Senior Receptionist');
    END IF;
END $$;

-- ============================================================================
-- SEED DATA: 7. DOCTORS (All 18 Dr. Romantic Doctors)
-- ============================================================================
INSERT INTO Doctors (FullName, KoreanName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable) VALUES
('Master Kim (Boo Yong-joo)', '김사부 / 부용주', 'Male', 'Heart', '+82 33-560-0001', 'kimsabu@doldam.kr', 'Surgery Suite 1', 'Seasons 1, 2 & 3', 'master_kim.png', TRUE, TRUE),
('Dr. Kang Dong-joo', '강동주', 'Male', 'General', '+82 33-560-0002', 'kang.dongjoo@doldam.kr', 'Trauma Suite 101', 'Season 1 & Season 3', 'kang_dongjoo.png', TRUE, TRUE),
('Dr. Yoon Seo-jung', '윤서정', 'Female', 'Heart', '+82 33-560-0003', 'yoon.seojung@doldam.kr', 'ER Fast Track 102', 'Season 1 & Season 3', 'yoon_seojung.png', TRUE, TRUE),
('Dr. Seo Woo-jin', '서우진', 'Male', 'General', '+82 33-560-0005', 'seo.woojin@doldam.kr', 'Surgery Suite 104', 'Season 2 & Season 3', 'seo_woojin.png', TRUE, TRUE),
('Dr. Cha Eun-jae', '차은재', 'Female', 'Lung', '+82 33-560-0006', 'cha.eunjae@doldam.kr', 'Cardiac Clinic 203', 'Season 2 & Season 3', 'cha_eunjae.png', TRUE, TRUE),
('Dr. Park Min-guk', '박민국', 'Male', 'Cancer', '+82 33-560-0004', 'park.minguk@doldam.kr', 'Director Suite 401', 'Season 2 & Season 3', 'park_minguk.png', TRUE, TRUE),
('Dr. Cha Jin-man', '차진만', 'Male', 'Heart', '+82 33-560-0007', 'cha.jinman@doldam.kr', 'Trauma Chief Suite 501', 'Season 3', 'cha_jinman.png', TRUE, TRUE),
('Dr. Bae Moon-jeong ("Dr. Bones")', '배문정', 'Male', 'General', '+82 33-560-0008', 'bae.bones@doldam.kr', 'Bone & Joint Clinic 301', 'Season 2 & Season 3', 'bae_moonjeong.png', TRUE, TRUE),
('Dr. Yoon Ah-reum', '윤아름', 'Female', 'General', '+82 33-560-0009', 'yoon.ahreum@doldam.kr', 'ER Observation 106', 'Season 2 & Season 3', 'yoon_ahreum.png', TRUE, TRUE),
('Dr. Jung In-soo', '정인수', 'Male', 'General', '+82 33-560-0010', 'jung.insoo@doldam.kr', 'ER Lead Room 105', 'Seasons 1, 2 & 3', 'jung_insoo.png', TRUE, TRUE),
('Dr. Do In-beom', '도인범', 'Male', 'General', '+82 33-560-0011', 'do.inbeom@doldam.kr', 'Surgery Clinic 103', 'Season 1 & Season 2', 'do_inbeom.png', TRUE, TRUE),
('Dr. Lee Sun-woong', '이선웅', 'Male', 'Lung', '+82 33-560-0012', 'lee.sunwoong@doldam.kr', 'Fellow Station 205', 'Season 3', 'lee_sunwoong.png', TRUE, TRUE),
('Dr. Jang Dong-hwa', '장동화', 'Male', 'General', '+82 33-560-0013', 'jang.donghwa@doldam.kr', 'Resident Room 108', 'Season 3', 'jang_donghwa.png', TRUE, TRUE),
('Dr. Yang Ho-joon', '양호준', 'Male', 'Cancer', '+82 33-560-0014', 'yang.hojoon@doldam.kr', 'Clinic Room 107', 'Season 2 & Season 3', 'yang_hojoon.png', TRUE, TRUE),
('Dr. Nam Do-il', '남도일', 'Male', 'General', '+82 33-560-0015', 'nam.doil@doldam.kr', 'OR Prep 201', 'Seasons 1, 2 & 3', 'nam_doil.png', TRUE, TRUE),
('Dr. Shim Hye-jin', '심혜진', 'Female', 'General', '+82 33-560-0016', 'shim.hyejin@doldam.kr', 'ICU Office 204', 'Season 2', 'shim_hyejin.png', TRUE, TRUE),
('Dr. Yeo Woon-young', '여운영', 'Male', 'General', '+82 33-560-0017', 'director.yeo@doldam.kr', 'Clinic Room 202', 'Season 1 & Season 2', 'yeo_woonyoung.png', TRUE, TRUE),
('Dr. Song Hyun-chul', '송현철', 'Male', 'General', '+82 33-560-0018', 'song.hyunchul@doldam.kr', 'Geosan Liaison Suite 303', 'Season 1 & Season 2', 'song_hyunchul.png', TRUE, TRUE)
ON CONFLICT (DoctorID) DO NOTHING;

-- ============================================================================
-- SEED DATA: 6. USERS (Password: doldam123 for ALL roles)
-- ============================================================================
INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES
('admin', 'doldam123', 'Chief Jang Gi-tae (Doldam Admin)', 'Admin', TRUE),
('administrator', 'doldam123', 'System Administrator', 'Admin', TRUE),
('kimsabu', 'doldam123', 'Master Kim (Dr. Boo Yong-joo)', 'Doctor', TRUE),
('doctor', 'doldam123', 'Master Kim (Chief Surgeon)', 'Doctor', TRUE),
('seowoojin', 'doldam123', 'Dr. Seo Woo-jin', 'Doctor', TRUE),
('chaeunjae', 'doldam123', 'Dr. Cha Eun-jae', 'Doctor', TRUE),
('kangdongjoo', 'doldam123', 'Dr. Kang Dong-joo', 'Doctor', TRUE),
('nurse', 'doldam123', 'Chief Head Nurse Oh Myung-sim', 'Nurse', TRUE),
('headnurse.oh', 'doldam123', 'Chief Head Nurse Oh Myung-sim', 'Nurse', TRUE),
('nurse.euntak', 'doldam123', 'Senior Staff Nurse Park Eun-tak', 'Nurse', TRUE),
('reception', 'doldam123', 'Medical Receptionist Lee Jung-ah', 'Receptionist', TRUE),
('receptionist', 'doldam123', 'Medical Receptionist Lee Jung-ah', 'Receptionist', TRUE),
('manager', 'doldam123', 'Hospital Director Dr. Park Min-guk', 'Manager', TRUE),
('parkminguk', 'doldam123', 'Hospital Director Dr. Park Min-guk', 'Manager', TRUE)
ON CONFLICT (Username) DO UPDATE 
SET Password = EXCLUDED.Password, FullName = EXCLUDED.FullName, Role = EXCLUDED.Role;

-- Ensure all users in Users table have password doldam123
UPDATE Users SET Password = 'doldam123';

-- ============================================================================
-- SEED DATA: 9. ROOMS (Rooms 101 - 110)
-- ============================================================================
INSERT INTO Rooms (RoomNumber, RoomType, TotalBeds, FloorNumber, IsAvailable) VALUES
(101, 'Trauma Bay', 1, 1, TRUE),
(102, 'Emergency Bay', 1, 1, TRUE),
(103, 'Emergency Bay', 1, 1, TRUE),
(104, 'Emergency Bay', 1, 1, TRUE),
(105, 'Emergency Bay', 1, 1, TRUE),
(106, 'ICU', 1, 2, TRUE),
(107, 'ICU', 1, 2, TRUE),
(108, 'General Ward', 1, 3, TRUE),
(109, 'General Ward', 1, 3, TRUE),
(110, 'General Ward', 1, 3, TRUE)
ON CONFLICT (RoomNumber) DO NOTHING;

-- Seed Beds 101-110
INSERT INTO Beds (RoomID, BedNumber, Status)
SELECT RoomID, CONCAT('Bed-', RoomNumber), 'Available'
FROM Rooms
ON CONFLICT (RoomID, BedNumber) DO NOTHING;

-- ============================================================================
-- SEED DATA: 8. SAMPLE PATIENTS
-- ============================================================================
INSERT INTO Patients (PatientCode, FullName, Age, Disease, Gender, DateOfBirth, PhoneNumber, BloodGroup, Address, EmergencyContactName, EmergencyContactPhone, Status, IsDischarged, RoomNumber, BillAmount, AssignedDoctorID, RegisteredDate) VALUES
('PAT-2026-001', 'Shin Myung-ho (Casino Chairman)', 72, 'Heart', 'Male', '1951-04-12', '+82 10-1111-2222', 'AB+', 'Casino Hill Manor 1, Jeongseon', 'Secretary Kim', '+82 10-9999-1111', 'Inpatient', FALSE, 101, 2500.0, 1, CURRENT_TIMESTAMP - INTERVAL '5 days'),
('PAT-2026-002', 'Captain Choi (Coast Guard)', 41, 'Lung', 'Male', '1984-08-20', '+82 10-3333-4444', 'O+', 'East Sea Maritime Rescue Base 4', 'Officer Park', '+82 10-8888-2222', 'Inpatient', FALSE, 102, 1450.0, 5, CURRENT_TIMESTAMP - INTERVAL '3 days'),
('PAT-2026-003', 'Assemblywoman Ko Kyung-sook', 53, 'Cancer', 'Female', '1972-11-05', '+82 10-2222-3333', 'A+', 'National Assembly Residences 102', 'Chief of Staff Lee', '+82 10-7777-3333', 'Inpatient', FALSE, 103, 3200.0, 6, CURRENT_TIMESTAMP - INTERVAL '2 days'),
('PAT-2026-004', 'Kim Min-kyu (Ski Athlete)', 23, 'General', 'Male', '2002-02-14', '+82 10-4444-5555', 'B+', 'High1 Ski Resort Athletes Quarters', 'Coach Han', '+82 10-6666-4444', 'Inpatient', FALSE, 104, 850.0, 8, CURRENT_TIMESTAMP - INTERVAL '1 day'),
('PAT-2026-005', 'Park Ji-won (Forest Firefighter)', 32, 'Lung', 'Female', '1993-06-25', '+82 10-5555-6666', 'O-', 'Gangwon Forestry Disaster Base', 'Commander Kang', '+82 10-5555-0000', 'Emergency', FALSE, 105, 500.0, 2, CURRENT_TIMESTAMP),
('PAT-2026-006', 'Han Ha-neul (Student)', 15, 'General', 'Female', '2010-09-18', '+82 10-6666-7777', 'A-', 'Doldam-eup Town Center 24', 'Mother Song', '+82 10-4444-1111', 'Discharged', TRUE, NULL, 0.0, 4, CURRENT_TIMESTAMP - INTERVAL '10 days')
ON CONFLICT (PatientID) DO NOTHING;

-- Bind Inpatients to Beds
UPDATE Beds SET Status = 'Occupied', CurrentPatientID = 1 WHERE RoomID = (SELECT RoomID FROM Rooms WHERE RoomNumber = 101);
UPDATE Beds SET Status = 'Occupied', CurrentPatientID = 2 WHERE RoomID = (SELECT RoomID FROM Rooms WHERE RoomNumber = 102);
UPDATE Beds SET Status = 'Occupied', CurrentPatientID = 3 WHERE RoomID = (SELECT RoomID FROM Rooms WHERE RoomNumber = 103);
UPDATE Beds SET Status = 'Occupied', CurrentPatientID = 4 WHERE RoomID = (SELECT RoomID FROM Rooms WHERE RoomNumber = 104);
UPDATE Rooms SET IsAvailable = FALSE WHERE RoomNumber IN (101, 102, 103, 104);

-- Seed Sample Appointments
INSERT INTO Appointments (PatientID, DoctorID, AppointmentDateTime, Status, Reason) VALUES
(1, 1, CURRENT_TIMESTAMP + INTERVAL '2 hours', 'Scheduled', 'Artificial Pacemaker Post-Op Follow-up'),
(2, 5, CURRENT_TIMESTAMP + INTERVAL '4 hours', 'Scheduled', 'Pulmonary Contusion Respiratory Assessment'),
(3, 6, CURRENT_TIMESTAMP + INTERVAL '1 day', 'Scheduled', 'Abdominal Surgical Oncology Review'),
(4, 8, CURRENT_TIMESTAMP + INTERVAL '1 day 2 hours', 'Scheduled', 'Right Knee Complex ACL Rehabilitation')
ON CONFLICT (AppointmentID) DO NOTHING;

-- ============================================================================
-- SEED DATA: 17. MEDICINES (Emergency & Inpatient Formulary)
-- ============================================================================
INSERT INTO Medicines (MedicineCode, BrandName, GenericName, Category, DosageForm, Strength, StockQuantity, ReorderLevel, UnitPrice, ExpiryDate, Manufacturer) VALUES
('MED-001', 'EpiPen / Epinephrine', 'Epinephrine HCl', 'Emergency Resuscitation', 'Injection', '1mg / 1mL', 50, 15, 25.00, CURRENT_DATE + INTERVAL '2 years', 'Daehan Pharmaceuticals'),
('MED-002', 'Norepinephrine', 'Norepinephrine Tartrate', 'Vasopressor / Critical Care', 'Injection', '4mg / 4mL', 45, 10, 30.00, CURRENT_DATE + INTERVAL '2 years', 'JW Pharmaceutical'),
('MED-003', 'Cefazolin Inj', 'Cefazolin Sodium', 'Antibiotic / Prophylaxis', 'Injection', '1g Vial', 120, 25, 12.50, CURRENT_DATE + INTERVAL '3 years', 'Chong Kun Dang'),
('MED-004', 'Normal Saline 0.9%', 'Sodium Chloride 0.9%', 'IV Fluid Replacement', 'IV Fluid', '1000 mL Bag', 250, 50, 6.00, CURRENT_DATE + INTERVAL '3 years', 'JW Pharmaceutical'),
('MED-005', 'Hartmann Solution', 'Compound Sodium Lactate (LR)', 'IV Fluid Resuscitation', 'IV Fluid', '1000 mL Bag', 200, 40, 7.50, CURRENT_DATE + INTERVAL '3 years', 'JW Pharmaceutical'),
('MED-006', 'Fentanyl Citrate', 'Fentanyl', 'Analgesic / Anesthetic', 'Injection', '100mcg / 2mL', 60, 20, 18.00, CURRENT_DATE + INTERVAL '2 years', 'Hana Pharm'),
('MED-007', 'Propofol Inj', 'Propofol 1%', 'General Anesthetic', 'Injection', '200mg / 20mL', 40, 10, 22.00, CURRENT_DATE + INTERVAL '2 years', 'Dongkook Pharm'),
('MED-008', 'Tranexamic Acid', 'Tranexamic Acid (TXA)', 'Hemostatic / Trauma Hemorrhage', 'Injection', '500mg / 5mL', 80, 20, 15.00, CURRENT_DATE + INTERVAL '2 years', 'Yuhan Corporation'),
('MED-009', 'Aspirin Cardio', 'Acetylsalicylic Acid', 'Antiplatelet', 'Tablet', '100mg', 500, 100, 0.50, CURRENT_DATE + INTERVAL '3 years', 'Bayer Korea'),
('MED-010', 'Atorvastatin Tab', 'Atorvastatin Calcium', 'Cardiovascular / Statin', 'Tablet', '20mg', 400, 80, 1.20, CURRENT_DATE + INTERVAL '3 years', 'Pfizer Korea'),
('MED-011', 'Pantoprazole Inj', 'Pantoprazole Sodium', 'Gastrointestinal PPI', 'Injection', '40mg Vial', 90, 20, 10.00, CURRENT_DATE + INTERVAL '2 years', 'Takeda Korea'),
('MED-012', 'Midazolam Inj', 'Midazolam HCl', 'Sedative / Anticonvulsant', 'Injection', '5mg / 5mL', 55, 15, 14.00, CURRENT_DATE + INTERVAL '2 years', 'Bukwang Pharm')
ON CONFLICT (MedicineCode) DO NOTHING;

-- Seed Hospital Settings
INSERT INTO HospitalSettings (SettingKey, SettingValue, Description) VALUES
('HospitalName', 'Doldam Hospital', 'Official hospital identity'),
('HospitalType', 'General Hospital & Regional Trauma Center', 'Operational facility classification'),
('DefaultPassword', 'doldam123', 'Universal system password'),
('EmergencyContact', '+82 33-560-0000', 'Trauma Bay 24/7 Hotline')
ON CONFLICT (SettingKey) DO UPDATE SET SettingValue = EXCLUDED.SettingValue;
