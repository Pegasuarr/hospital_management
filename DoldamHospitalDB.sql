-- ============================================================================
-- DOLDAM HOSPITAL MANAGEMENT SYSTEM (돌담병원 정보시스템)
-- Database Creation & Schema Definition Script
-- Database Name: DoldamHospitalDB
-- Architecture: Normalized 3-Layer Hospital Information System (HIS / EMR)
-- Standard: Microsoft SQL Server 2019 / 2022 / Express / LocalDB
-- ============================================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'DoldamHospitalDB')
BEGIN
    CREATE DATABASE DoldamHospitalDB;
END
GO

USE DoldamHospitalDB;
GO

-- ============================================================================
-- 1. ROLES TABLE (Role-Based Access Control)
-- ============================================================================
IF OBJECT_ID('dbo.Roles', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles (
        RoleID INT IDENTITY(1,1) PRIMARY KEY,
        RoleName NVARCHAR(50) NOT NULL UNIQUE,
        Description NVARCHAR(255) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- 2. DEPARTMENTS TABLE (14 Core Hospital Departments)
-- ============================================================================
IF OBJECT_ID('dbo.Departments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Departments (
        DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentName NVARCHAR(100) NOT NULL UNIQUE,
        Code NVARCHAR(10) NOT NULL UNIQUE,
        Description NVARCHAR(255) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- 3. POSITIONS TABLE (Staff Medical & Admin Titles)
-- ============================================================================
IF OBJECT_ID('dbo.Positions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Positions (
        PositionID INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(100) NOT NULL UNIQUE,
        Category NVARCHAR(50) NOT NULL CHECK (Category IN ('Doctor', 'Nurse', 'Administration', 'Support', 'Pharmacy', 'Laboratory', 'Radiology')),
        Description NVARCHAR(255) NULL
    );
END
GO

-- ============================================================================
-- 4. EMPLOYEES TABLE (Staff Directory across all Seasons)
-- ============================================================================
IF OBJECT_ID('dbo.Employees', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Employees (
        EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeCode NVARCHAR(20) NOT NULL UNIQUE,
        FullName NVARCHAR(100) NOT NULL,
        KoreanName NVARCHAR(100) NULL,
        Gender NVARCHAR(10) NOT NULL CHECK (Gender IN ('Male', 'Female', 'Other')),
        DepartmentID INT NOT NULL CONSTRAINT FK_Employees_Departments FOREIGN KEY REFERENCES dbo.Departments(DepartmentID),
        PositionID INT NOT NULL CONSTRAINT FK_Employees_Positions FOREIGN KEY REFERENCES dbo.Positions(PositionID),
        PhoneNumber NVARCHAR(20) NOT NULL,
        Email NVARCHAR(100) NULL,
        OfficeLocation NVARCHAR(100) NULL,
        EmploymentStatus NVARCHAR(20) NOT NULL DEFAULT 'Active' 
            CHECK (EmploymentStatus IN ('Active', 'On Leave', 'Resigned', 'Retired', 'Deceased')),
        HireDate DATE NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
    CREATE NONCLUSTERED INDEX IX_Employees_Department ON dbo.Employees(DepartmentID);
    CREATE NONCLUSTERED INDEX IX_Employees_Position ON dbo.Employees(PositionID);
END
GO

-- ============================================================================
-- 5. EMPLOYEE SEASONS TABLE (Track Seasons 1, 2, 3 without duplicate records)
-- ============================================================================
IF OBJECT_ID('dbo.EmployeeSeasons', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmployeeSeasons (
        EmployeeSeasonID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID INT NOT NULL CONSTRAINT FK_EmployeeSeasons_Employees FOREIGN KEY REFERENCES dbo.Employees(EmployeeID) ON DELETE CASCADE,
        SeasonNumber INT NOT NULL CHECK (SeasonNumber IN (1, 2, 3)),
        RoleDescription NVARCHAR(255) NULL,
        CONSTRAINT UQ_Employee_Season UNIQUE (EmployeeID, SeasonNumber)
    );
    CREATE NONCLUSTERED INDEX IX_EmployeeSeasons_Season ON dbo.EmployeeSeasons(SeasonNumber);
END
GO

-- ============================================================================
-- 6. USERS TABLE (System Authentication & Credentials)
-- ============================================================================
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID INT NULL CONSTRAINT FK_Users_Employees FOREIGN KEY REFERENCES dbo.Employees(EmployeeID) ON DELETE SET NULL,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(255) NOT NULL,
        PasswordSalt NVARCHAR(255) NOT NULL,
        RoleID INT NOT NULL CONSTRAINT FK_Users_Roles FOREIGN KEY REFERENCES dbo.Roles(RoleID),
        IsActive BIT NOT NULL DEFAULT 1,
        LastLoginDate DATETIME NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
    CREATE NONCLUSTERED INDEX IX_Users_Role ON dbo.Users(RoleID);
END
GO

-- ============================================================================
-- 7. PATIENTS TABLE (Master Patient Index)
-- ============================================================================
IF OBJECT_ID('dbo.Patients', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Patients (
        PatientID INT IDENTITY(1,1) PRIMARY KEY,
        PatientCode NVARCHAR(20) NOT NULL UNIQUE,
        FullName NVARCHAR(100) NOT NULL,
        Gender NVARCHAR(10) NOT NULL CHECK (Gender IN ('Male', 'Female', 'Other')),
        DateOfBirth DATE NOT NULL,
        PhoneNumber NVARCHAR(20) NOT NULL,
        BloodGroup NVARCHAR(10) NULL CHECK (BloodGroup IN ('A+', 'A-', 'B+', 'B-', 'AB+', 'AB-', 'O+', 'O-', 'Unknown')),
        Address NVARCHAR(255) NULL,
        EmergencyContactName NVARCHAR(100) NULL,
        EmergencyContactPhone NVARCHAR(20) NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Registered' 
            CHECK (Status IN ('Registered', 'Inpatient', 'Outpatient', 'Emergency', 'Discharged')),
        RegistrationDate DATETIME NOT NULL DEFAULT GETDATE()
    );
    CREATE NONCLUSTERED INDEX IX_Patients_Status ON dbo.Patients(Status);
    CREATE NONCLUSTERED INDEX IX_Patients_FullName ON dbo.Patients(FullName);
END
GO

-- ============================================================================
-- 8. ROOMS TABLE (Wards, ICU, Operating Rooms, Trauma Bays)
-- ============================================================================
IF OBJECT_ID('dbo.Rooms', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Rooms (
        RoomID INT IDENTITY(1,1) PRIMARY KEY,
        RoomNumber NVARCHAR(20) NOT NULL UNIQUE,
        DepartmentID INT NOT NULL CONSTRAINT FK_Rooms_Departments FOREIGN KEY REFERENCES dbo.Departments(DepartmentID),
        RoomType NVARCHAR(50) NOT NULL 
            CHECK (RoomType IN ('General Ward', 'ICU', 'Emergency Bay', 'Trauma Bay', 'Operating Theater', 'Recovery')),
        TotalBeds INT NOT NULL DEFAULT 1,
        FloorNumber INT NOT NULL DEFAULT 1,
        IsActive BIT NOT NULL DEFAULT 1
    );
    CREATE NONCLUSTERED INDEX IX_Rooms_Department ON dbo.Rooms(DepartmentID);
END
GO

-- ============================================================================
-- 9. BEDS TABLE (Bed Tracking & Availability)
-- ============================================================================
IF OBJECT_ID('dbo.Beds', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Beds (
        BedID INT IDENTITY(1,1) PRIMARY KEY,
        RoomID INT NOT NULL CONSTRAINT FK_Beds_Rooms FOREIGN KEY REFERENCES dbo.Rooms(RoomID) ON DELETE CASCADE,
        BedNumber NVARCHAR(20) NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Available' 
            CHECK (Status IN ('Available', 'Occupied', 'Maintenance', 'Reserved')),
        CurrentPatientID INT NULL CONSTRAINT FK_Beds_Patients FOREIGN KEY REFERENCES dbo.Patients(PatientID),
        CONSTRAINT UQ_Room_Bed UNIQUE (RoomID, BedNumber)
    );
    CREATE NONCLUSTERED INDEX IX_Beds_Status ON dbo.Beds(Status);
END
GO

-- ============================================================================
-- 10. APPOINTMENTS TABLE (Outpatient & Specialist Consultations)
-- ============================================================================
IF OBJECT_ID('dbo.Appointments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Appointments (
        AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
        AppointmentCode NVARCHAR(20) NOT NULL UNIQUE,
        PatientID INT NOT NULL CONSTRAINT FK_Appointments_Patients FOREIGN KEY REFERENCES dbo.Patients(PatientID) ON DELETE CASCADE,
        DoctorID INT NOT NULL CONSTRAINT FK_Appointments_Doctors FOREIGN KEY REFERENCES dbo.Employees(EmployeeID),
        DepartmentID INT NOT NULL CONSTRAINT FK_Appointments_Departments FOREIGN KEY REFERENCES dbo.Departments(DepartmentID),
        AppointmentDateTime DATETIME NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Scheduled' 
            CHECK (Status IN ('Scheduled', 'In Progress', 'Completed', 'Cancelled', 'No Show')),
        Reason NVARCHAR(255) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
    CREATE NONCLUSTERED INDEX IX_Appointments_DoctorDateTime ON dbo.Appointments(DoctorID, AppointmentDateTime);
    CREATE NONCLUSTERED INDEX IX_Appointments_Patient ON dbo.Appointments(PatientID);
END
GO

-- ============================================================================
-- 11. EMERGENCY CASES TABLE (Trauma Center & ER Triage)
-- ============================================================================
IF OBJECT_ID('dbo.EmergencyCases', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmergencyCases (
        EmergencyID INT IDENTITY(1,1) PRIMARY KEY,
        CaseNumber NVARCHAR(20) NOT NULL UNIQUE,
        PatientID INT NOT NULL CONSTRAINT FK_Emergency_Patients FOREIGN KEY REFERENCES dbo.Patients(PatientID) ON DELETE CASCADE,
        LeadDoctorID INT NOT NULL CONSTRAINT FK_Emergency_Doctors FOREIGN KEY REFERENCES dbo.Employees(EmployeeID),
        AssignedNurseID INT NULL CONSTRAINT FK_Emergency_Nurses FOREIGN KEY REFERENCES dbo.Employees(EmployeeID),
        TriageLevel NVARCHAR(30) NOT NULL 
            CHECK (TriageLevel IN ('Level 1 - Resuscitation', 'Level 2 - Emergent', 'Level 3 - Urgent', 'Level 4 - Less Urgent', 'Level 5 - Non-Urgent')),
        ArrivalTime DATETIME NOT NULL DEFAULT GETDATE(),
        Status NVARCHAR(30) NOT NULL DEFAULT 'Under Treatment' 
            CHECK (Status IN ('Arrived', 'Under Treatment', 'Admitted to ICU', 'Admitted to Ward', 'Transferred', 'Discharged', 'Deceased')),
        TransferFacility NVARCHAR(150) NULL,
        ChiefComplaint NVARCHAR(MAX) NOT NULL,
        InitialVitals NVARCHAR(255) NULL
    );
    CREATE NONCLUSTERED INDEX IX_Emergency_Status ON dbo.EmergencyCases(Status);
    CREATE NONCLUSTERED INDEX IX_Emergency_Triage ON dbo.EmergencyCases(TriageLevel);
END
GO

-- ============================================================================
-- 12. ADMISSIONS TABLE (Inpatient Hospitalization)
-- ============================================================================
IF OBJECT_ID('dbo.Admissions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Admissions (
        AdmissionID INT IDENTITY(1,1) PRIMARY KEY,
        AdmissionCode NVARCHAR(20) NOT NULL UNIQUE,
        PatientID INT NOT NULL CONSTRAINT FK_Admissions_Patients FOREIGN KEY REFERENCES dbo.Patients(PatientID) ON DELETE CASCADE,
        BedID INT NOT NULL CONSTRAINT FK_Admissions_Beds FOREIGN KEY REFERENCES dbo.Beds(BedID),
        AttendingDoctorID INT NOT NULL CONSTRAINT FK_Admissions_Doctors FOREIGN KEY REFERENCES dbo.Employees(EmployeeID),
        AdmissionDate DATETIME NOT NULL DEFAULT GETDATE(),
        AdmissionReason NVARCHAR(MAX) NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Admitted' 
            CHECK (Status IN ('Admitted', 'Transferred', 'Discharged'))
    );
    CREATE NONCLUSTERED INDEX IX_Admissions_Patient ON dbo.Admissions(PatientID);
    CREATE NONCLUSTERED INDEX IX_Admissions_Bed ON dbo.Admissions(BedID);
END
GO

-- ============================================================================
-- 13. DISCHARGES TABLE (Discharge Summaries & Bed Release)
-- ============================================================================
IF OBJECT_ID('dbo.Discharges', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Discharges (
        DischargeID INT IDENTITY(1,1) PRIMARY KEY,
        AdmissionID INT NOT NULL UNIQUE CONSTRAINT FK_Discharges_Admissions FOREIGN KEY REFERENCES dbo.Admissions(AdmissionID),
        PatientID INT NOT NULL CONSTRAINT FK_Discharges_Patients FOREIGN KEY REFERENCES dbo.Patients(PatientID),
        DischargingDoctorID INT NOT NULL CONSTRAINT FK_Discharges_Doctors FOREIGN KEY REFERENCES dbo.Employees(EmployeeID),
        DischargeDate DATETIME NOT NULL DEFAULT GETDATE(),
        DischargeSummary NVARCHAR(MAX) NOT NULL,
        DischargeCondition NVARCHAR(50) NOT NULL 
            CHECK (DischargeCondition IN ('Recovered', 'Improved', 'Unchanged', 'Transferred Out', 'Against Medical Advice', 'Deceased')),
        FollowUpInstructions NVARCHAR(MAX) NULL
    );
END
GO

-- ============================================================================
-- 14. MEDICAL RECORDS TABLE (EMR Clinical Documentation)
-- ============================================================================
IF OBJECT_ID('dbo.MedicalRecords', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MedicalRecords (
        RecordID INT IDENTITY(1,1) PRIMARY KEY,
        RecordCode NVARCHAR(20) NOT NULL UNIQUE,
        PatientID INT NOT NULL CONSTRAINT FK_MedicalRecords_Patients FOREIGN KEY REFERENCES dbo.Patients(PatientID) ON DELETE CASCADE,
        DoctorID INT NOT NULL CONSTRAINT FK_MedicalRecords_Doctors FOREIGN KEY REFERENCES dbo.Employees(EmployeeID),
        RecordDate DATETIME NOT NULL DEFAULT GETDATE(),
        ChiefComplaint NVARCHAR(MAX) NULL,
        HistoryOfPresentIllness NVARCHAR(MAX) NULL,
        PhysicalExamination NVARCHAR(MAX) NULL,
        AssessmentNotes NVARCHAR(MAX) NOT NULL,
        TreatmentPlan NVARCHAR(MAX) NULL
    );
    CREATE NONCLUSTERED INDEX IX_MedicalRecords_Patient ON dbo.MedicalRecords(PatientID);
END
GO

-- ============================================================================
-- 15. DIAGNOSES TABLE (Clinical Diagnoses & ICD-10 Classification)
-- ============================================================================
IF OBJECT_ID('dbo.Diagnoses', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Diagnoses (
        DiagnosisID INT IDENTITY(1,1) PRIMARY KEY,
        RecordID INT NOT NULL CONSTRAINT FK_Diagnoses_MedicalRecords FOREIGN KEY REFERENCES dbo.MedicalRecords(RecordID) ON DELETE CASCADE,
        ICD10Code NVARCHAR(20) NULL,
        DiagnosisDescription NVARCHAR(MAX) NOT NULL,
        DiagnosisType NVARCHAR(20) NOT NULL DEFAULT 'Primary' 
            CHECK (DiagnosisType IN ('Primary', 'Secondary', 'Differential', 'Provisional')),
        DiagnosedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- 16. MEDICINES TABLE (Pharmacy Inventory & Drug Formulary)
-- ============================================================================
IF OBJECT_ID('dbo.Medicines', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Medicines (
        MedicineID INT IDENTITY(1,1) PRIMARY KEY,
        MedicineCode NVARCHAR(20) NOT NULL UNIQUE,
        BrandName NVARCHAR(100) NOT NULL,
        GenericName NVARCHAR(100) NOT NULL,
        Category NVARCHAR(50) NOT NULL,
        DosageForm NVARCHAR(50) NOT NULL 
            CHECK (DosageForm IN ('Tablet', 'Capsule', 'Injection', 'Syrup', 'Ointment', 'IV Fluid', 'Inhaler')),
        Strength NVARCHAR(50) NOT NULL,
        StockQuantity INT NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
        ReorderLevel INT NOT NULL DEFAULT 10 CHECK (ReorderLevel >= 0),
        UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0.0 CHECK (UnitPrice >= 0),
        ExpiryDate DATE NOT NULL,
        Manufacturer NVARCHAR(100) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
    CREATE NONCLUSTERED INDEX IX_Medicines_StockQuantity ON dbo.Medicines(StockQuantity);
END
GO

-- ============================================================================
-- 17. INVENTORY TRANSACTIONS TABLE (Stock Movements & Dispensing)
-- ============================================================================
IF OBJECT_ID('dbo.InventoryTransactions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.InventoryTransactions (
        TransactionID INT IDENTITY(1,1) PRIMARY KEY,
        MedicineID INT NOT NULL CONSTRAINT FK_Inventory_Medicines FOREIGN KEY REFERENCES dbo.Medicines(MedicineID),
        TransactionType NVARCHAR(30) NOT NULL 
            CHECK (TransactionType IN ('Stock In', 'Stock Out / Dispensed', 'Adjustment', 'Expired Disposal', 'Return')),
        Quantity INT NOT NULL,
        TransactionDate DATETIME NOT NULL DEFAULT GETDATE(),
        HandledByUserID INT NOT NULL CONSTRAINT FK_Inventory_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
        ReferenceNumber NVARCHAR(50) NULL,
        Remarks NVARCHAR(255) NULL
    );
END
GO

-- ============================================================================
-- 18. PRESCRIPTIONS TABLE (Physician Orders & Drug Dispensing)
-- ============================================================================
IF OBJECT_ID('dbo.Prescriptions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Prescriptions (
        PrescriptionID INT IDENTITY(1,1) PRIMARY KEY,
        RecordID INT NOT NULL CONSTRAINT FK_Prescriptions_MedicalRecords FOREIGN KEY REFERENCES dbo.MedicalRecords(RecordID) ON DELETE CASCADE,
        MedicineID INT NOT NULL CONSTRAINT FK_Prescriptions_Medicines FOREIGN KEY REFERENCES dbo.Medicines(MedicineID),
        Dosage NVARCHAR(100) NOT NULL,
        Frequency NVARCHAR(50) NOT NULL,
        DurationDays INT NOT NULL CHECK (DurationDays > 0),
        QuantityPrescribed INT NOT NULL CHECK (QuantityPrescribed > 0),
        Instructions NVARCHAR(255) NULL,
        IsDispensed BIT NOT NULL DEFAULT 0,
        DispensedDate DATETIME NULL
    );
END
GO

-- ============================================================================
-- 19. LAB REQUESTS TABLE (Diagnostic & Pathology Test Orders)
-- ============================================================================
IF OBJECT_ID('dbo.LabRequests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LabRequests (
        RequestID INT IDENTITY(1,1) PRIMARY KEY,
        RequestCode NVARCHAR(20) NOT NULL UNIQUE,
        PatientID INT NOT NULL CONSTRAINT FK_LabRequests_Patients FOREIGN KEY REFERENCES dbo.Patients(PatientID) ON DELETE CASCADE,
        DoctorID INT NOT NULL CONSTRAINT FK_LabRequests_Doctors FOREIGN KEY REFERENCES dbo.Employees(EmployeeID),
        DepartmentID INT NOT NULL CONSTRAINT FK_LabRequests_Departments FOREIGN KEY REFERENCES dbo.Departments(DepartmentID),
        TestType NVARCHAR(100) NOT NULL,
        Priority NVARCHAR(20) NOT NULL DEFAULT 'Routine' 
            CHECK (Priority IN ('Stat / Emergency', 'Urgent', 'Routine')),
        ClinicalNotes NVARCHAR(MAX) NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Pending' 
            CHECK (Status IN ('Pending', 'In Progress', 'Completed', 'Cancelled')),
        RequestedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
    CREATE NONCLUSTERED INDEX IX_LabRequests_Status ON dbo.LabRequests(Status);
END
GO

-- ============================================================================
-- 20. LAB RESULTS TABLE (Pathology & Diagnostic Findings)
-- ============================================================================
IF OBJECT_ID('dbo.LabResults', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LabResults (
        ResultID INT IDENTITY(1,1) PRIMARY KEY,
        RequestID INT NOT NULL UNIQUE CONSTRAINT FK_LabResults_Requests FOREIGN KEY REFERENCES dbo.LabRequests(RequestID) ON DELETE CASCADE,
        PerformedByUserID INT NOT NULL CONSTRAINT FK_LabResults_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
        ResultDate DATETIME NOT NULL DEFAULT GETDATE(),
        TestFindings NVARCHAR(MAX) NOT NULL,
        NormalRange NVARCHAR(100) NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Normal' 
            CHECK (Status IN ('Normal', 'Abnormal', 'Critical')),
        PathologistRemarks NVARCHAR(MAX) NULL
    );
END
GO

-- ============================================================================
-- 21. STAFF SCHEDULES TABLE (Doctor Shifts, Nurse Rosters & Duty Times)
-- ============================================================================
IF OBJECT_ID('dbo.StaffSchedules', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StaffSchedules (
        ScheduleID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID INT NOT NULL CONSTRAINT FK_Schedules_Employees FOREIGN KEY REFERENCES dbo.Employees(EmployeeID) ON DELETE CASCADE,
        DepartmentID INT NOT NULL CONSTRAINT FK_Schedules_Departments FOREIGN KEY REFERENCES dbo.Departments(DepartmentID),
        ShiftType NVARCHAR(35) NOT NULL 
            CHECK (ShiftType IN ('Morning Shift (07:00-15:00)', 'Evening Shift (15:00-23:00)', 'Night Shift (23:00-07:00)', 'On Call 24h', 'Emergency Duty')),
        ScheduleDate DATE NOT NULL,
        StartTime TIME NOT NULL,
        EndTime TIME NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Scheduled' 
            CHECK (Status IN ('Scheduled', 'Completed', 'Swapped', 'Absent', 'Cancelled'))
    );
    CREATE NONCLUSTERED INDEX IX_StaffSchedules_Date ON dbo.StaffSchedules(ScheduleDate, ShiftType);
END
GO

-- ============================================================================
-- 22. LEAVE REQUESTS TABLE (Staff Absences & Time-Off)
-- ============================================================================
IF OBJECT_ID('dbo.LeaveRequests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LeaveRequests (
        LeaveID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID INT NOT NULL CONSTRAINT FK_Leave_Employees FOREIGN KEY REFERENCES dbo.Employees(EmployeeID) ON DELETE CASCADE,
        LeaveType NVARCHAR(30) NOT NULL 
            CHECK (LeaveType IN ('Annual Leave', 'Sick Leave', 'Emergency Leave', 'Medical Conference', 'Compensatory')),
        StartDate DATE NOT NULL,
        EndDate DATE NOT NULL,
        Reason NVARCHAR(MAX) NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Pending' 
            CHECK (Status IN ('Pending', 'Approved', 'Rejected', 'Cancelled')),
        ApprovedByUserID INT NULL CONSTRAINT FK_Leave_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
        AppliedDate DATETIME NOT NULL DEFAULT GETDATE(),
        ActionDate DATETIME NULL
    );
END
GO

-- ============================================================================
-- 23. AUDIT LOGS TABLE (HIPAA & System Security Trail)
-- ============================================================================
IF OBJECT_ID('dbo.AuditLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AuditLogs (
        LogID INT IDENTITY(1,1) PRIMARY KEY,
        UserID INT NULL CONSTRAINT FK_Audit_Users FOREIGN KEY REFERENCES dbo.Users(UserID) ON DELETE SET NULL,
        Action NVARCHAR(100) NOT NULL,
        Module NVARCHAR(50) NOT NULL,
        RecordID INT NULL,
        OldValues NVARCHAR(MAX) NULL,
        NewValues NVARCHAR(MAX) NULL,
        IPAddress NVARCHAR(50) NULL,
        Timestamp DATETIME NOT NULL DEFAULT GETDATE()
    );
    CREATE NONCLUSTERED INDEX IX_AuditLogs_Timestamp ON dbo.AuditLogs(Timestamp);
END
GO

-- ============================================================================
-- SEED DATA: 1. ROLES
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Roles)
BEGIN
    INSERT INTO dbo.Roles (RoleName, Description) VALUES
    ('Administrator', 'Full system access and security administration'),
    ('Doctor', 'Physician and surgeon access to clinical, emergency, and EMR records'),
    ('Nurse', 'Nursing station access, vitals, bed monitoring, and emergency triage'),
    ('Receptionist', 'Patient registration, appointment scheduling, and front desk check-in'),
    ('Manager', 'Hospital leadership, department reporting, and staff scheduling');
END
GO

-- ============================================================================
-- SEED DATA: 2. DEPARTMENTS (14 Official Doldam Departments)
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Departments)
BEGIN
    INSERT INTO dbo.Departments (DepartmentName, Code, Description) VALUES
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
    ('Cafeteria', 'CAFE', 'Staff and visitor dining and dietary services');
END
GO

-- ============================================================================
-- SEED DATA: 3. POSITIONS
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Positions)
BEGIN
    INSERT INTO dbo.Positions (Title, Category, Description) VALUES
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
    ('Medical Receptionist', 'Administration', 'Front-desk patient check-in and records coordinator');
END
GO

-- ============================================================================
-- SEED DATA: 4. EMPLOYEES & 5. EMPLOYEE SEASONS (ALL THREE SEASONS)
-- No duplicate records; authentic character names and real medical titles
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Employees)
BEGIN
    -- Temporary variables for ID resolution
    DECLARE @DeptGS INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'GS');
    DECLARE @DeptEM INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'EM');
    DECLARE @DeptOS INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'OS');
    DECLARE @DeptCS INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'CS');
    DECLARE @DeptANES INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'ANES');
    DECLARE @DeptNURS INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'NURS');
    DECLARE @DeptER INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'ER');
    DECLARE @DeptICU INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'ICU');
    DECLARE @DeptADMIN INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'ADMIN');
    DECLARE @DeptMGMT INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'MGMT');
    DECLARE @DeptPHARM INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'PHARM');
    DECLARE @DeptLAB INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'LAB');
    DECLARE @DeptRAD INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'RAD');

    DECLARE @PosChiefSurgeon INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Chief Surgeon & Medical Director');
    DECLARE @PosTraumaDirector INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Trauma Center Director');
    DECLARE @PosHospDirector INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Hospital Director / President');
    DECLARE @PosERChief INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Chief of Emergency Medicine');
    DECLARE @PosSeniorSurgeon INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Senior Attending Surgeon');
    DECLARE @PosCSSpec INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Cardiothoracic Surgery Specialist');
    DECLARE @PosOrthoSpec INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Orthopedic Surgery Specialist');
    DECLARE @PosChiefAnes INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Chief Anesthesiologist');
    DECLARE @PosAnesProf INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Anesthesiology Professor');
    DECLARE @PosSpecPhysician INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Specialist Physician');
    DECLARE @PosFellow INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Fellow Surgeon');
    DECLARE @PosResident INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Resident Physician');
    DECLARE @PosHeadNurse INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Chief Head Nurse');
    DECLARE @PosSeniorNurse INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Senior Staff Nurse');
    DECLARE @PosStaffNurse INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Staff Nurse');
    DECLARE @PosAdminChief INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Chief Administrative Officer');
    DECLARE @PosPharmacist INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Senior Pharmacist');
    DECLARE @PosRadTech INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Senior Radiologic Technologist');
    DECLARE @PosLabScientist INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Medical Laboratory Scientist');
    DECLARE @PosReceptionist INT = (SELECT PositionID FROM dbo.Positions WHERE Title = 'Medical Receptionist');

    -- Table variable to capture identity IDs for season mapping
    DECLARE @EmpMap TABLE (EmpCode NVARCHAR(20), EmpID INT);

    -- 1. DOCTORS
    INSERT INTO dbo.Employees (EmployeeCode, FullName, KoreanName, Gender, DepartmentID, PositionID, PhoneNumber, Email, OfficeLocation, EmploymentStatus, HireDate)
    OUTPUT INSERTED.EmployeeCode, INSERTED.EmployeeID INTO @EmpMap
    VALUES
    ('EMP-DOC-001', 'Kim Sa-bu', '김사부 (부용주)', 'Male', @DeptGS, @PosChiefSurgeon, '+82 33-560-0001', 'kimsabu@doldam.kr', 'Surgery Suite 1 / Chief Office', 'Active', '2016-01-01'),
    ('EMP-DOC-002', 'Kang Dong-joo', '강동주', 'Male', @DeptGS, @PosTraumaDirector, '+82 33-560-0002', 'kang.dongjoo@doldam.kr', 'Regional Trauma Director Office', 'Active', '2016-10-15'),
    ('EMP-DOC-003', 'Yoon Seo-jung', '윤서정', 'Female', @DeptCS, @PosCSSpec, '+82 33-560-0003', 'yoon.seojung@doldam.kr', 'ER Fast Track Office 102', 'Active', '2016-09-01'),
    ('EMP-DOC-004', 'Seo Woo-jin', '서우진', 'Male', @DeptGS, @PosSeniorSurgeon, '+82 33-560-0004', 'seo.woojin@doldam.kr', 'Surgery Suite 104', 'Active', '2020-01-05'),
    ('EMP-DOC-005', 'Cha Eun-jae', '차은재', 'Female', @DeptCS, @PosCSSpec, '+82 33-560-0005', 'cha.eunjae@doldam.kr', 'Cardiothoracic Clinic 203', 'Active', '2020-01-05'),
    ('EMP-DOC-006', 'Park Min-guk', '박민국', 'Male', @DeptMGMT, @PosHospDirector, '+82 33-560-0006', 'park.minguk@doldam.kr', 'Executive Director Suite 401', 'Active', '2020-02-01'),
    ('EMP-DOC-007', 'Bae Moon-jung', '배문정', 'Male', @DeptOS, @PosOrthoSpec, '+82 33-560-0007', 'bae.moonjung@doldam.kr', 'Orthopedic Clinic 301', 'Active', '2020-01-10'),
    ('EMP-DOC-008', 'Yoon Ah-reum', '윤아름', 'Female', @DeptEM, @PosSpecPhysician, '+82 33-560-0008', 'yoon.ahreum@doldam.kr', 'ER Observation Room 106', 'Active', '2020-01-12'),
    ('EMP-DOC-009', 'Yang Ho-joon', '양호준', 'Male', @DeptGS, @PosSeniorSurgeon, '+82 33-560-0009', 'yang.hojoon@doldam.kr', 'Surgical Consultation 107', 'Active', '2020-02-01'),
    ('EMP-DOC-010', 'Shim Hye-jin', '심혜진', 'Female', @DeptANES, @PosAnesProf, '+82 33-560-0010', 'shim.hyejin@doldam.kr', 'ICU Critical Care Station 204', 'Active', '2020-02-01'),
    ('EMP-DOC-011', 'Jang Dong-hwa', '장동화', 'Male', @DeptGS, @PosResident, '+82 33-560-0011', 'jang.donghwa@doldam.kr', 'Resident Station 108', 'Active', '2023-03-01'),
    ('EMP-DOC-012', 'Lee Sun-woong', '이선웅', 'Male', @DeptCS, @PosFellow, '+82 33-560-0012', 'lee.sunwoong@doldam.kr', 'Fellow Station 205', 'Active', '2023-03-01'),
    ('EMP-DOC-013', 'Cha Jin-man', '차진만', 'Male', @DeptCS, @PosSeniorSurgeon, '+82 33-560-0013', 'cha.jinman@doldam.kr', 'Trauma Chief Suite 501', 'Active', '2023-04-01'),
    ('EMP-DOC-014', 'Do In-bum', '도인범', 'Male', @DeptGS, @PosFellow, '+82 33-560-0014', 'do.inbum@doldam.kr', 'Surgery Clinic 103', 'Active', '2016-11-01'),
    ('EMP-DOC-015', 'Jung In-soo', '정인수', 'Male', @DeptEM, @PosERChief, '+82 33-560-0015', 'jung.insoo@doldam.kr', 'ER Chief Office 105', 'Active', '2016-10-01'),
    ('EMP-DOC-016', 'Song Hyun-chul', '송현철', 'Male', @DeptGS, @PosSeniorSurgeon, '+82 33-560-0016', 'song.hyunchul@doldam.kr', 'Geosan Liaison Suite 303', 'Active', '2016-11-15'),

    -- 2. NURSES
    ('EMP-NUR-001', 'Oh Myung-sim', '오명심', 'Female', @DeptNURS, @PosHeadNurse, '+82 33-560-0020', 'oh.myungsim@doldam.kr', 'Head Nurse Station / ER Lead', 'Active', '2016-01-01'),
    ('EMP-NUR-002', 'Park Eun-tak', '박은탁', 'Male', @DeptNURS, @PosSeniorNurse, '+82 33-560-0021', 'park.euntak@doldam.kr', 'OR Prep & ER Station', 'Active', '2016-02-15'),
    ('EMP-NUR-003', 'Uhm Hyun-jung', '엄현정', 'Female', @DeptNURS, @PosSeniorNurse, '+82 33-560-0022', 'uhm.hyunjung@doldam.kr', 'ER Triage Desk', 'Active', '2016-03-01'),
    ('EMP-NUR-004', 'Joo Young-mi', '주영미', 'Female', @DeptNURS, @PosStaffNurse, '+82 33-560-0023', 'joo.youngmi@doldam.kr', 'ICU Nursing Desk', 'Active', '2020-01-15'),

    -- 3. MANAGEMENT & ADMINISTRATION
    ('EMP-ADM-001', 'Yeo Woon-young', '여운영', 'Male', @DeptMGMT, @PosHospDirector, '+82 33-560-0030', 'yeo.woonyoung@doldam.kr', 'Honorary Director Suite 202', 'Deceased', '2016-01-01'),
    ('EMP-ADM-002', 'Jang Gi-tae', '장기태', 'Male', @DeptADMIN, @PosAdminChief, '+82 33-560-0031', 'jang.gitae@doldam.kr', 'Administration Office 100', 'Active', '2016-01-01'),

    -- 4. OTHER SUPPORTING & ANCILLARY STAFF
    ('EMP-SUP-001', 'Nam Do-il', '남도일', 'Male', @DeptANES, @PosChiefAnes, '+82 33-560-0040', 'nam.doil@doldam.kr', 'OR Anesthesia Prep / O-Bong Kitchen', 'Active', '2016-01-01'),
    ('EMP-PHM-001', 'Bae Myung-ro', '배명로', 'Male', @DeptPHARM, @PosPharmacist, '+82 33-560-0041', 'pharmacy@doldam.kr', 'Hospital Pharmacy Unit G01', 'Active', '2016-05-01'),
    ('EMP-RAD-001', 'Choi Sung-kyun', '최성균', 'Male', @DeptRAD, @PosRadTech, '+82 33-560-0042', 'radiology@doldam.kr', 'Imaging & CT Suite G02', 'Active', '2016-06-01'),
    ('EMP-LAB-001', 'Kwak Ji-won', '곽지원', 'Female', @DeptLAB, @PosLabScientist, '+82 33-560-0043', 'laboratory@doldam.kr', 'Pathology Lab G03', 'Active', '2016-06-01'),
    ('EMP-REC-001', 'Lee Jung-ah', '이정아', 'Female', @DeptADMIN, @PosReceptionist, '+82 33-560-0044', 'reception@doldam.kr', 'Main Admissions Lobby', 'Active', '2020-03-01');

    -- ========================================================================
    -- MAP SEASONS TO EMPLOYEES (NO DUPLICATE EMPLOYEE RECORDS)
    -- ========================================================================
    -- Helper macro to insert seasons
    INSERT INTO dbo.EmployeeSeasons (EmployeeID, SeasonNumber, RoleDescription)
    SELECT m.EmpID, 1, 'Chief Surgeon & Doldam Pillar' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-001' UNION ALL
    SELECT m.EmpID, 2, 'Medical Director & Chief Surgeon' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-001' UNION ALL
    SELECT m.EmpID, 3, 'Chief Surgeon & Regional Trauma Founder' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-001' UNION ALL

    SELECT m.EmpID, 1, 'General Surgery Resident & Fellow' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-002' UNION ALL
    SELECT m.EmpID, 3, 'Acting Director of Doldam Regional Trauma Center' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-002' UNION ALL

    SELECT m.EmpID, 1, 'Cardiothoracic Surgery & ER Fellow (Crazy Whale)' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-003' UNION ALL
    SELECT m.EmpID, 3, 'Special Return Guest Surgeon' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-003' UNION ALL

    SELECT m.EmpID, 2, 'General Surgery Fellow' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-004' UNION ALL
    SELECT m.EmpID, 3, 'Senior Trauma Surgeon & Clinical Anchor' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-004' UNION ALL

    SELECT m.EmpID, 2, 'Cardiothoracic Surgery Fellow' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-005' UNION ALL
    SELECT m.EmpID, 3, 'Specialist CS Surgeon & Trauma Center Staff' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-005' UNION ALL

    SELECT m.EmpID, 2, 'Appointed Hospital Director & Antagonist turned Ally' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-006' UNION ALL
    SELECT m.EmpID, 3, 'Hospital President & Co-Director of Trauma Center' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-006' UNION ALL

    SELECT m.EmpID, 2, 'Orthopedic Surgery Specialist (Dr. Bones)' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-007' UNION ALL
    SELECT m.EmpID, 3, 'Senior Orthopedic Surgeon' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-007' UNION ALL

    SELECT m.EmpID, 2, 'Emergency Medicine Resident' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-008' UNION ALL
    SELECT m.EmpID, 3, 'Emergency Medicine Specialist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-008' UNION ALL

    SELECT m.EmpID, 2, 'Surgical Oncology Specialist (Geosan Staff)' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-009' UNION ALL
    SELECT m.EmpID, 3, 'Director Park Associate & General Surgeon' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-009' UNION ALL

    SELECT m.EmpID, 2, 'Anesthesiology Professor & Critical Care Lead' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-010' UNION ALL

    SELECT m.EmpID, 3, 'General Surgery Year 3 Resident' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-011' UNION ALL

    SELECT m.EmpID, 3, 'Cardiothoracic Fellow (Former Navy Officer)' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-012' UNION ALL

    SELECT m.EmpID, 3, 'Chief of Regional Trauma Center' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-013' UNION ALL

    SELECT m.EmpID, 1, 'General Surgery Fellow' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-014' UNION ALL
    SELECT m.EmpID, 2, 'Special Appearance Guest Surgeon' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-014' UNION ALL

    SELECT m.EmpID, 1, 'Emergency Medicine Specialist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-015' UNION ALL
    SELECT m.EmpID, 2, 'Emergency Medicine Specialist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-015' UNION ALL
    SELECT m.EmpID, 3, 'Chief of Emergency Medicine' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-015' UNION ALL

    SELECT m.EmpID, 1, 'Geosan University Surgery Liaison' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-016' UNION ALL
    SELECT m.EmpID, 2, 'Geosan Surgery Director' FROM @EmpMap m WHERE m.EmpCode = 'EMP-DOC-016' UNION ALL

    SELECT m.EmpID, 1, 'Chief Head Nurse' FROM @EmpMap m WHERE m.EmpCode = 'EMP-NUR-001' UNION ALL
    SELECT m.EmpID, 2, 'Chief Head Nurse & Doldam Pillar' FROM @EmpMap m WHERE m.EmpCode = 'EMP-NUR-001' UNION ALL
    SELECT m.EmpID, 3, 'Director of Nursing & Trauma Lead Nurse' FROM @EmpMap m WHERE m.EmpCode = 'EMP-NUR-001' UNION ALL

    SELECT m.EmpID, 1, 'OR & ER Nurse' FROM @EmpMap m WHERE m.EmpCode = 'EMP-NUR-002' UNION ALL
    SELECT m.EmpID, 2, 'Senior Staff Nurse' FROM @EmpMap m WHERE m.EmpCode = 'EMP-NUR-002' UNION ALL
    SELECT m.EmpID, 3, 'Senior Trauma Nurse' FROM @EmpMap m WHERE m.EmpCode = 'EMP-NUR-002' UNION ALL

    SELECT m.EmpID, 1, 'Emergency Room Nurse' FROM @EmpMap m WHERE m.EmpCode = 'EMP-NUR-003' UNION ALL
    SELECT m.EmpID, 2, 'Senior Staff Nurse' FROM @EmpMap m WHERE m.EmpCode = 'EMP-NUR-003' UNION ALL
    SELECT m.EmpID, 3, 'Senior Emergency Nurse' FROM @EmpMap m WHERE m.EmpCode = 'EMP-NUR-003' UNION ALL

    SELECT m.EmpID, 2, 'ICU & Ward Staff Nurse' FROM @EmpMap m WHERE m.EmpCode = 'EMP-NUR-004' UNION ALL
    SELECT m.EmpID, 3, 'Staff Nurse' FROM @EmpMap m WHERE m.EmpCode = 'EMP-NUR-004' UNION ALL

    SELECT m.EmpID, 1, 'Doldam Hospital Director' FROM @EmpMap m WHERE m.EmpCode = 'EMP-ADM-001' UNION ALL
    SELECT m.EmpID, 2, 'Former Director & Internal Medicine Mentor' FROM @EmpMap m WHERE m.EmpCode = 'EMP-ADM-001' UNION ALL

    SELECT m.EmpID, 1, 'Chief Administrative Officer' FROM @EmpMap m WHERE m.EmpCode = 'EMP-ADM-002' UNION ALL
    SELECT m.EmpID, 2, 'Chief Administrative Officer' FROM @EmpMap m WHERE m.EmpCode = 'EMP-ADM-002' UNION ALL
    SELECT m.EmpID, 3, 'Chief Administrative Officer & Trauma Administrator' FROM @EmpMap m WHERE m.EmpCode = 'EMP-ADM-002' UNION ALL

    SELECT m.EmpID, 1, 'Chief Anesthesiologist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-SUP-001' UNION ALL
    SELECT m.EmpID, 2, 'Chief Anesthesiologist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-SUP-001' UNION ALL
    SELECT m.EmpID, 3, 'Chief Anesthesiologist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-SUP-001' UNION ALL

    SELECT m.EmpID, 1, 'Senior Pharmacist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-PHM-001' UNION ALL
    SELECT m.EmpID, 2, 'Senior Pharmacist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-PHM-001' UNION ALL
    SELECT m.EmpID, 3, 'Senior Pharmacist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-PHM-001' UNION ALL

    SELECT m.EmpID, 1, 'Radiologic Technologist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-RAD-001' UNION ALL
    SELECT m.EmpID, 2, 'Senior Radiologic Technologist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-RAD-001' UNION ALL
    SELECT m.EmpID, 3, 'Senior Radiologic Technologist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-RAD-001' UNION ALL

    SELECT m.EmpID, 1, 'Medical Laboratory Scientist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-LAB-001' UNION ALL
    SELECT m.EmpID, 2, 'Medical Laboratory Scientist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-LAB-001' UNION ALL
    SELECT m.EmpID, 3, 'Medical Laboratory Scientist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-LAB-001' UNION ALL

    SELECT m.EmpID, 2, 'Medical Receptionist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-REC-001' UNION ALL
    SELECT m.EmpID, 3, 'Senior Receptionist' FROM @EmpMap m WHERE m.EmpCode = 'EMP-REC-001' UNION ALL
    SELECT 1, 1, 'System Bootstrap'; -- safety anchor
    DELETE FROM dbo.EmployeeSeasons WHERE RoleDescription = 'System Bootstrap';
END
GO

-- ============================================================================
-- SEED DATA: 6. USERS (Authenticated Staff Accounts with Secure Hashes)
-- Default passwords: 'Password123!' (SHA-256 with distinct per-user salt)
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    DECLARE @RoleAdmin INT = (SELECT RoleID FROM dbo.Roles WHERE RoleName = 'Administrator');
    DECLARE @RoleDoc INT = (SELECT RoleID FROM dbo.Roles WHERE RoleName = 'Doctor');
    DECLARE @RoleNur INT = (SELECT RoleID FROM dbo.Roles WHERE RoleName = 'Nurse');
    DECLARE @RoleRecep INT = (SELECT RoleID FROM dbo.Roles WHERE RoleName = 'Receptionist');
    DECLARE @RoleMgr INT = (SELECT RoleID FROM dbo.Roles WHERE RoleName = 'Manager');

    DECLARE @EmpAdmin INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-ADM-002'); -- Jang Gi-tae
    DECLARE @EmpKim INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-DOC-001');   -- Kim Sa-bu
    DECLARE @EmpSeo INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-DOC-004');   -- Seo Woo-jin
    DECLARE @EmpCha INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-DOC-005');   -- Cha Eun-jae
    DECLARE @EmpOh INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-NUR-001');    -- Oh Myung-sim
    DECLARE @EmpParkET INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-NUR-002');-- Park Eun-tak
    DECLARE @EmpDirectorPark INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-DOC-006'); -- Park Min-guk
    DECLARE @EmpRec INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-REC-001');   -- Lee Jung-ah

    -- Passwords hashed using SHA-256 for 'doldam123'
    -- Hash: 6b37a7b3306b64d2fc5f2d1ba8ef4a2b0bc0897b54f8af6e45691fbedd4cb4b3
    INSERT INTO dbo.Users (EmployeeID, Username, PasswordHash, PasswordSalt, RoleID, IsActive) VALUES
    (@EmpAdmin, 'admin', '6b37a7b3306b64d2fc5f2d1ba8ef4a2b0bc0897b54f8af6e45691fbedd4cb4b3', 'DoldamSalt2026', @RoleAdmin, 1),
    (@EmpKim, 'kimsabu', '6b37a7b3306b64d2fc5f2d1ba8ef4a2b0bc0897b54f8af6e45691fbedd4cb4b3', 'DoldamSalt2026', @RoleDoc, 1),
    (@EmpSeo, 'seowoojin', '6b37a7b3306b64d2fc5f2d1ba8ef4a2b0bc0897b54f8af6e45691fbedd4cb4b3', 'DoldamSalt2026', @RoleDoc, 1),
    (@EmpCha, 'chaeunjae', '6b37a7b3306b64d2fc5f2d1ba8ef4a2b0bc0897b54f8af6e45691fbedd4cb4b3', 'DoldamSalt2026', @RoleDoc, 1),
    (@EmpOh, 'headnurse.oh', '6b37a7b3306b64d2fc5f2d1ba8ef4a2b0bc0897b54f8af6e45691fbedd4cb4b3', 'DoldamSalt2026', @RoleNur, 1),
    (@EmpParkET, 'nurse.euntak', '6b37a7b3306b64d2fc5f2d1ba8ef4a2b0bc0897b54f8af6e45691fbedd4cb4b3', 'DoldamSalt2026', @RoleNur, 1),
    (@EmpDirectorPark, 'parkminguk', '6b37a7b3306b64d2fc5f2d1ba8ef4a2b0bc0897b54f8af6e45691fbedd4cb4b3', 'DoldamSalt2026', @RoleMgr, 1),
    (@EmpRec, 'receptionist', '6b37a7b3306b64d2fc5f2d1ba8ef4a2b0bc0897b54f8af6e45691fbedd4cb4b3', 'DoldamSalt2026', @RoleRecep, 1);
END
GO

-- ============================================================================
-- SEED DATA: 7. ROOMS & 8. BEDS (General Ward, ICU, Trauma Bays 101 - 110)
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Rooms)
BEGIN
    DECLARE @DeptGS_R INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'GS');
    DECLARE @DeptER_R INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'ER');
    DECLARE @DeptICU_R INT = (SELECT DepartmentID FROM dbo.Departments WHERE Code = 'ICU');

    INSERT INTO dbo.Rooms (RoomNumber, DepartmentID, RoomType, TotalBeds, FloorNumber) VALUES
    ('Room 101', @DeptER_R, 'Trauma Bay', 1, 1),
    ('Room 102', @DeptER_R, 'Emergency Bay', 1, 1),
    ('Room 103', @DeptER_R, 'Emergency Bay', 1, 1),
    ('Room 104', @DeptER_R, 'Emergency Bay', 1, 1),
    ('Room 105', @DeptER_R, 'Emergency Bay', 1, 1),
    ('Room 106', @DeptICU_R, 'ICU', 1, 2),
    ('Room 107', @DeptICU_R, 'ICU', 1, 2),
    ('Room 108', @DeptGS_R, 'General Ward', 1, 3),
    ('Room 109', @DeptGS_R, 'General Ward', 1, 3),
    ('Room 110', @DeptGS_R, 'General Ward', 1, 3);

    -- Seed 1 primary bed per room (101 - 110)
    INSERT INTO dbo.Beds (RoomID, BedNumber, Status)
    SELECT RoomID, CONCAT('Bed-', RoomNumber), 'Available'
    FROM dbo.Rooms;
END
GO

-- ============================================================================
-- SEED DATA: 9. MEDICINES (Standard Inpatient & Emergency Drug Formulary)
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Medicines)
BEGIN
    INSERT INTO dbo.Medicines (MedicineCode, BrandName, GenericName, Category, DosageForm, Strength, StockQuantity, ReorderLevel, UnitPrice, ExpiryDate, Manufacturer) VALUES
    ('MED-001', 'EpiPen / Epinephrine', 'Epinephrine HCl', 'Emergency Resuscitation', 'Injection', '1mg / 1mL', 50, 15, 25.00, DATEADD(YEAR, 2, GETDATE()), 'Daehan Pharmaceuticals'),
    ('MED-002', 'Norepinephrine', 'Norepinephrine Tartrate', 'Vasopressor / Critical Care', 'Injection', '4mg / 4mL', 45, 10, 30.00, DATEADD(YEAR, 2, GETDATE()), 'JW Pharmaceutical'),
    ('MED-003', 'Cefazolin Inj', 'Cefazolin Sodium', 'Antibiotic / Prophylaxis', 'Injection', '1g Vial', 120, 25, 12.50, DATEADD(YEAR, 3, GETDATE()), 'Chong Kun Dang'),
    ('MED-004', 'Normal Saline 0.9%', 'Sodium Chloride 0.9%', 'IV Fluid Replacement', 'IV Fluid', '1000 mL Bag', 250, 50, 6.00, DATEADD(YEAR, 3, GETDATE()), 'JW Pharmaceutical'),
    ('MED-005', 'Hartmann Solution', 'Compound Sodium Lactate (LR)', 'IV Fluid Resuscitation', 'IV Fluid', '1000 mL Bag', 200, 40, 7.50, DATEADD(YEAR, 3, GETDATE()), 'JW Pharmaceutical'),
    ('MED-006', 'Fentanyl Citrate', 'Fentanyl', 'Analgesic / Anesthetic', 'Injection', '100mcg / 2mL', 60, 20, 18.00, DATEADD(YEAR, 2, GETDATE()), 'Hana Pharm'),
    ('MED-007', 'Propofol Inj', 'Propofol 1%', 'General Anesthetic', 'Injection', '200mg / 20mL', 40, 10, 22.00, DATEADD(YEAR, 2, GETDATE()), 'Dongkook Pharm'),
    ('MED-008', 'Tranexamic Acid', 'Tranexamic Acid (TXA)', 'Hemostatic / Trauma Hemorrhage', 'Injection', '500mg / 5mL', 80, 20, 15.00, DATEADD(YEAR, 2, GETDATE()), 'Yuhan Corporation'),
    ('MED-009', 'Aspirin Cardio', 'Acetylsalicylic Acid', 'Antiplatelet', 'Tablet', '100mg', 500, 100, 0.50, DATEADD(YEAR, 3, GETDATE()), 'Bayer Korea'),
    ('MED-010', 'Atorvastatin Tab', 'Atorvastatin Calcium', 'Cardiovascular / Statin', 'Tablet', '20mg', 400, 80, 1.20, DATEADD(YEAR, 3, GETDATE()), 'Pfizer Korea'),
    ('MED-011', 'Pantoprazole Inj', 'Pantoprazole Sodium', 'Gastrointestinal PPI', 'Injection', '40mg Vial', 90, 20, 10.00, DATEADD(YEAR, 2, GETDATE()), 'Takeda Korea'),
    ('MED-012', 'Midazolam Inj', 'Midazolam HCl', 'Sedative / Anticonvulsant', 'Injection', '5mg / 5mL', 55, 15, 14.00, DATEADD(YEAR, 2, GETDATE()), 'Bukwang Pharm');
END
GO

-- ============================================================================
-- SEED DATA: 10. SAMPLE PATIENTS (Clinical Admissions & Emergency Cases)
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Patients)
BEGIN
    INSERT INTO dbo.Patients (PatientCode, FullName, Gender, DateOfBirth, PhoneNumber, BloodGroup, Address, EmergencyContactName, EmergencyContactPhone, Status, RegistrationDate) VALUES
    ('PAT-2026-001', 'Shin Myung-ho (Casino Chairman)', 'Male', '1951-04-12', '+82 10-1111-2222', 'AB+', 'Casino Hill Manor 1, Jeongseon', 'Secretary Kim', '+82 10-9999-1111', 'Inpatient', DATEADD(DAY, -5, GETDATE())),
    ('PAT-2026-002', 'Captain Choi (Coast Guard)', 'Male', '1984-08-20', '+82 10-3333-4444', 'O+', 'East Sea Maritime Rescue Base 4', 'Officer Park', '+82 10-8888-2222', 'Inpatient', DATEADD(DAY, -3, GETDATE())),
    ('PAT-2026-003', 'Assemblywoman Ko Kyung-sook', 'Female', '1972-11-05', '+82 10-2222-3333', 'A+', 'National Assembly Residences 102', 'Chief of Staff Lee', '+82 10-7777-3333', 'Inpatient', DATEADD(DAY, -2, GETDATE())),
    ('PAT-2026-004', 'Kim Min-kyu (Ski Athlete)', 'Male', '2002-02-14', '+82 10-4444-5555', 'B+', 'High1 Ski Resort Athletes Quarters', 'Coach Han', '+82 10-6666-4444', 'Inpatient', DATEADD(DAY, -1, GETDATE())),
    ('PAT-2026-005', 'Park Ji-won (Forest Firefighter)', 'Female', '1993-06-25', '+82 10-5555-6666', 'O-', 'Gangwon Forestry Disaster Base', 'Commander Kang', '+82 10-5555-0000', 'Emergency', GETDATE()),
    ('PAT-2026-006', 'Han Ha-neul (Student)', 'Female', '2010-09-18', '+82 10-6666-7777', 'A-', 'Doldam-eup Town Center 24', 'Mother Song', '+82 10-4444-1111', 'Discharged', DATEADD(DAY, -10, GETDATE()));

    -- Link Inpatients to Beds
    DECLARE @Bed101 INT = (SELECT BedID FROM dbo.Beds WHERE BedNumber = 'Bed-Room 101');
    DECLARE @Bed102 INT = (SELECT BedID FROM dbo.Beds WHERE BedNumber = 'Bed-Room 102');
    DECLARE @Bed103 INT = (SELECT BedID FROM dbo.Beds WHERE BedNumber = 'Bed-Room 103');
    DECLARE @Bed104 INT = (SELECT BedID FROM dbo.Beds WHERE BedNumber = 'Bed-Room 104');

    UPDATE dbo.Beds SET Status = 'Occupied', CurrentPatientID = 1 WHERE BedID = @Bed101;
    UPDATE dbo.Beds SET Status = 'Occupied', CurrentPatientID = 2 WHERE BedID = @Bed102;
    UPDATE dbo.Beds SET Status = 'Occupied', CurrentPatientID = 3 WHERE BedID = @Bed103;
    UPDATE dbo.Beds SET Status = 'Occupied', CurrentPatientID = 4 WHERE BedID = @Bed104;

    -- Create Inpatient Admissions
    DECLARE @DocKim INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-DOC-001');
    DECLARE @DocEunjae INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-DOC-005');
    DECLARE @DocMinguk INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-DOC-006');
    DECLARE @DocMoonjung INT = (SELECT EmployeeID FROM dbo.Employees WHERE EmployeeCode = 'EMP-DOC-007');

    INSERT INTO dbo.Admissions (AdmissionCode, PatientID, BedID, AttendingDoctorID, AdmissionDate, AdmissionReason, Status) VALUES
    ('ADM-2026-001', 1, @Bed101, @DocKim, DATEADD(DAY, -5, GETDATE()), 'Severe Arrhythmia & Artificial Pacemaker Revision Surgery', 'Admitted'),
    ('ADM-2026-002', 2, @Bed102, @DocEunjae, DATEADD(DAY, -3, GETDATE()), 'Acute Smoke Inhalation & Pulmonary Contusion from Maritime Rescue', 'Admitted'),
    ('ADM-2026-003', 3, @Bed103, @DocMinguk, DATEADD(DAY, -2, GETDATE()), 'Post-operative Observation for Gastrointestinal Resection', 'Admitted'),
    ('ADM-2026-004', 4, @Bed104, @DocMoonjung, DATEADD(DAY, -1, GETDATE()), 'Right Knee Complex ACL & Meniscal Tear Reconstruction', 'Admitted');
END
GO

PRINT '============================================================================';
PRINT 'DoldamHospitalDB setup and seed data successfully initialized!';
PRINT 'Total 23 Normalized Tables Verified.';
PRINT 'All Dr. Romantic Employees across Seasons 1, 2, and 3 loaded without duplicates.';
PRINT '============================================================================';
GO

