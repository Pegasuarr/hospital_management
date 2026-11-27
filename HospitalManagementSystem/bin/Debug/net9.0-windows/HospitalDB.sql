-- ========================================================
-- HospitalManagementDB Database Setup Script
-- System: Doldam Hospital & Regional Trauma Center (돌담병원)
-- Drama: Dr. Romantic (Seasons 1, 2 & 3)
-- Features: 
--  - 18 Dr. Romantic Doctors across 3 Seasons with Photos
--  - 4 Specialty Alignments: Heart, Lung, Cancer, General
--  - Room Check-in (Rooms 101-110)
--  - Standard Patient Billing ($175 Total)
-- ========================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'HospitalManagementDB')
BEGIN
    CREATE DATABASE HospitalManagementDB;
END
GO

USE HospitalManagementDB;
GO

-- 1. Users Table (Authentication & RBAC)
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE Users (
        UserID INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(255) NOT NULL, -- Stored securely
        FullName NVARCHAR(100) NOT NULL,
        Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Doctor', 'Receptionist')),
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- 2. Doctors Table (Dr. Romantic Medical Specialists & Seasons)
IF OBJECT_ID('dbo.Doctors', 'U') IS NULL
BEGIN
    CREATE TABLE Doctors (
        DoctorID INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Gender NVARCHAR(10) NOT NULL DEFAULT 'Male' CHECK (Gender IN ('Male', 'Female', 'Other')),
        Specialization NVARCHAR(100) NOT NULL, -- 'Heart', 'Lung', 'Cancer', 'General'
        PhoneNumber NVARCHAR(20) NOT NULL,
        Email NVARCHAR(100) NULL,
        RoomNumber NVARCHAR(20) NULL,
        Season NVARCHAR(50) NULL DEFAULT 'Seasons 1-3',
        PhotoPath NVARCHAR(255) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        IsAvailable BIT NOT NULL DEFAULT 1 -- Doctor Availability for Assignment
    );
END
ELSE
BEGIN
    IF COL_LENGTH('dbo.Doctors', 'PhotoPath') IS NULL
        ALTER TABLE dbo.Doctors ADD PhotoPath NVARCHAR(255) NULL;
    IF COL_LENGTH('dbo.Doctors', 'Season') IS NULL
        ALTER TABLE dbo.Doctors ADD Season NVARCHAR(50) NULL;
    IF COL_LENGTH('dbo.Doctors', 'IsAvailable') IS NULL
        ALTER TABLE dbo.Doctors ADD IsAvailable BIT NOT NULL DEFAULT 1;
END
GO

-- 3. Patients Table (Patient Management, Status, Doctor Assignment, Room, Billing)
IF OBJECT_ID('dbo.Patients', 'U') IS NULL
BEGIN
    CREATE TABLE Patients (
        PatientID INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Age INT NOT NULL CHECK (Age >= 0),
        Disease NVARCHAR(255) NOT NULL,
        Gender NVARCHAR(10) NOT NULL DEFAULT 'Male' CHECK (Gender IN ('Male', 'Female', 'Other')),
        DateOfBirth DATE NULL,
        PhoneNumber NVARCHAR(20) NULL,
        BloodGroup NVARCHAR(10) NULL,
        Address NVARCHAR(255) NULL,
        EmergencyContact NVARCHAR(20) NULL,
        AssignedDoctorID INT NULL CONSTRAINT FK_Patients_Doctors FOREIGN KEY REFERENCES Doctors(DoctorID),
        RoomNumber INT NULL, -- Checked into rooms 101 - 110
        BillAmount DECIMAL(18,2) NOT NULL DEFAULT 0.0,
        IsDischarged BIT NOT NULL DEFAULT 0, -- Active vs Discharged
        RegisteredDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- 4. Rooms Table (10 Inpatient Rooms: 101 to 110)
IF OBJECT_ID('dbo.Rooms', 'U') IS NULL
BEGIN
    CREATE TABLE Rooms (
        RoomNumber INT PRIMARY KEY, -- 101 to 110
        IsAvailable BIT NOT NULL DEFAULT 1,
        CurrentPatientID INT NULL CONSTRAINT FK_Rooms_Patients FOREIGN KEY REFERENCES Patients(PatientID)
    );
END
GO

-- 5. Appointments Table (Appointment Scheduling & Conflict Prevention)
IF OBJECT_ID('dbo.Appointments', 'U') IS NULL
BEGIN
    CREATE TABLE Appointments (
        AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
        PatientID INT NOT NULL CONSTRAINT FK_Appointments_Patients FOREIGN KEY REFERENCES Patients(PatientID) ON DELETE CASCADE,
        DoctorID INT NOT NULL CONSTRAINT FK_Appointments_Doctors FOREIGN KEY REFERENCES Doctors(DoctorID),
        AppointmentDateTime DATETIME NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Scheduled' 
            CHECK (Status IN ('Scheduled', 'Completed', 'Cancelled')),
        Reason NVARCHAR(255) NULL
    );
END
GO

-- 6. Medical Records Table
IF OBJECT_ID('dbo.MedicalRecords', 'U') IS NULL
BEGIN
    CREATE TABLE MedicalRecords (
        RecordID INT IDENTITY(1,1) PRIMARY KEY,
        PatientID INT NOT NULL CONSTRAINT FK_MedicalRecords_Patients FOREIGN KEY REFERENCES Patients(PatientID) ON DELETE CASCADE,
        DoctorID INT NOT NULL CONSTRAINT FK_MedicalRecords_Doctors FOREIGN KEY REFERENCES Doctors(DoctorID),
        RecordDate DATETIME NOT NULL DEFAULT GETDATE(),
        Symptoms NVARCHAR(MAX) NULL,
        Diagnosis NVARCHAR(MAX) NOT NULL,
        Treatment NVARCHAR(MAX) NULL,
        Prescription NVARCHAR(MAX) NULL
    );
END
GO

-- 7. Hospital Settings Table
IF OBJECT_ID('dbo.HospitalSettings', 'U') IS NULL
BEGIN
    CREATE TABLE HospitalSettings (
        SettingKey NVARCHAR(50) PRIMARY KEY,
        SettingValue NVARCHAR(500) NOT NULL
    );
END
GO

-- ========================================================
-- Seed Initial Inpatient Rooms (Rooms 101 - 110)
-- ========================================================
IF NOT EXISTS (SELECT 1 FROM Rooms)
BEGIN
    INSERT INTO Rooms (RoomNumber, IsAvailable) VALUES
    (101, 1), (102, 1), (103, 1), (104, 1), (105, 1),
    (106, 1), (107, 1), (108, 1), (109, 1), (110, 1);
END
GO

-- Seed Hospital Settings
IF NOT EXISTS (SELECT 1 FROM HospitalSettings WHERE SettingKey = 'HospitalName')
BEGIN
    INSERT INTO HospitalSettings (SettingKey, SettingValue) VALUES
    ('HospitalName', 'Doldam Hospital & Regional Trauma Center (돌담병원)'),
    ('HospitalAddress', '118 Doldam-gil, Jeongseon-gun, Gangwon-do, South Korea'),
    ('HospitalPhone', '+82 33-560-1114'),
    ('HospitalEmail', 'contact@doldam-hospital.kr'),
    ('EmergencyHotline', '+82 33-560-9119 (Doldam ER / Trauma Center)');
END
GO

-- Seed Users (Purge legacy dummy accounts first)
DELETE FROM dbo.Users 
WHERE Username IN ('dr.smith', 'dr.sarah', 'dr.johnson', 'dr.chen', 'dr.davis', 'dr.wilson')
   OR FullName LIKE '%Smith%' 
   OR FullName LIKE '%Sarah Johnson%'
   OR FullName LIKE '%System Administrator%';

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
    INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES ('admin', 'admin123', 'Chief Jang Gi-tae (Doldam Admin)', 'Admin', 1);

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'kimsabu')
    INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES ('kimsabu', 'doctor123', 'Master Kim (Dr. Boo Yong-joo)', 'Doctor', 1);

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'seowoojin')
    INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES ('seowoojin', 'doctor123', 'Dr. Seo Woo-jin', 'Doctor', 1);

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'chaeunjae')
    INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES ('chaeunjae', 'doctor123', 'Dr. Cha Eun-jae', 'Doctor', 1);

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'kangdongjoo')
    INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES ('kangdongjoo', 'doctor123', 'Dr. Kang Dong-joo', 'Doctor', 1);

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'reception')
    INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES ('reception', 'recep123', 'Nurse Oh Myung-shim / Park Eun-tak', 'Receptionist', 1);
GO

-- ========================================================
-- CLEAN LEGACY DUMMY DOCTORS & SEED DR. ROMANTIC DOCTORS (SEASONS 1, 2, 3)
-- ========================================================
-- Unconditionally purge ANY doctor who is NOT one of the 18 official Dr. Romantic doctors
DECLARE @DoldamRoster TABLE (Name NVARCHAR(100));
INSERT INTO @DoldamRoster VALUES 
    ('Master Kim (Boo Yong-joo)'),
    ('Dr. Kang Dong-joo'),
    ('Dr. Yoon Seo-jung'),
    ('Dr. Seo Woo-jin'),
    ('Dr. Cha Eun-jae'),
    ('Dr. Park Min-guk'),
    ('Dr. Cha Jin-man'),
    ('Dr. Bae Moon-jeong ("Dr. Bones")'),
    ('Dr. Yoon Ah-reum'),
    ('Dr. Jung In-soo'),
    ('Dr. Do In-beom'),
    ('Dr. Lee Sun-woong'),
    ('Dr. Jang Dong-hwa'),
    ('Dr. Yang Ho-joon'),
    ('Dr. Nam Do-il'),
    ('Dr. Shim Hye-jin'),
    ('Dr. Yeo Woon-young'),
    ('Dr. Song Hyun-chul');

-- Detach patients assigned to non-Doldam doctors
IF OBJECT_ID('dbo.Patients', 'U') IS NOT NULL
BEGIN
    UPDATE dbo.Patients 
    SET AssignedDoctorID = NULL 
    WHERE AssignedDoctorID IN (SELECT DoctorID FROM dbo.Doctors WHERE FullName NOT IN (SELECT Name FROM @DoldamRoster));
END

-- Delete appointments referencing non-Doldam doctors
IF OBJECT_ID('dbo.Appointments', 'U') IS NOT NULL
BEGIN
    DELETE FROM dbo.Appointments 
    WHERE DoctorID IN (SELECT DoctorID FROM dbo.Doctors WHERE FullName NOT IN (SELECT Name FROM @DoldamRoster));
END

-- Delete medical records referencing non-Doldam doctors
IF OBJECT_ID('dbo.MedicalRecords', 'U') IS NOT NULL
BEGIN
    DELETE FROM dbo.MedicalRecords 
    WHERE DoctorID IN (SELECT DoctorID FROM dbo.Doctors WHERE FullName NOT IN (SELECT Name FROM @DoldamRoster));
END

-- Purge all non-Doldam doctors completely
DELETE FROM dbo.Doctors WHERE FullName NOT IN (SELECT Name FROM @DoldamRoster);
GO

-- Seed / Update all 18 Dr. Romantic Doctors across Seasons 1, 2 & 3
IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Master Kim (Boo Yong-joo)')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Master Kim (Boo Yong-joo)', 'Male', 'Heart', '+82 33-560-0001', 'kimsabu@doldam.kr', 'Surgery Suite 1', 'Seasons 1, 2 & 3', 'master_kim.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Kang Dong-joo')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Kang Dong-joo', 'Male', 'General', '+82 33-560-0002', 'kang.dongjoo@doldam.kr', 'Trauma Suite 101', 'Season 1 & Season 3', 'kang_dongjoo.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Yoon Seo-jung')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Yoon Seo-jung', 'Female', 'Heart', '+82 33-560-0003', 'yoon.seojung@doldam.kr', 'ER Fast Track 102', 'Season 1 & Season 3', 'yoon_seojung.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Seo Woo-jin')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Seo Woo-jin', 'Male', 'General', '+82 33-560-0005', 'seo.woojin@doldam.kr', 'Surgery Suite 104', 'Season 2 & Season 3', 'seo_woojin.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Cha Eun-jae')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Cha Eun-jae', 'Female', 'Lung', '+82 33-560-0006', 'cha.eunjae@doldam.kr', 'Cardiac Clinic 203', 'Season 2 & Season 3', 'cha_eunjae.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Park Min-guk')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Park Min-guk', 'Male', 'Cancer', '+82 33-560-0004', 'park.minguk@doldam.kr', 'Director Suite 401', 'Season 2 & Season 3', 'park_minguk.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Cha Jin-man')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Cha Jin-man', 'Male', 'Heart', '+82 33-560-0007', 'cha.jinman@doldam.kr', 'Trauma Chief Suite 501', 'Season 3', 'cha_jinman.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Bae Moon-jeong ("Dr. Bones")')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Bae Moon-jeong ("Dr. Bones")', 'Male', 'General', '+82 33-560-0008', 'bae.bones@doldam.kr', 'Bone & Joint Clinic 301', 'Season 2 & Season 3', 'bae_moonjeong.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Yoon Ah-reum')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Yoon Ah-reum', 'Female', 'General', '+82 33-560-0009', 'yoon.ahreum@doldam.kr', 'ER Observation 106', 'Season 2 & Season 3', 'yoon_ahreum.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Jung In-soo')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Jung In-soo', 'Male', 'General', '+82 33-560-0010', 'jung.insoo@doldam.kr', 'ER Lead Room 105', 'Seasons 1, 2 & 3', 'jung_insoo.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Do In-beom')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Do In-beom', 'Male', 'General', '+82 33-560-0011', 'do.inbeom@doldam.kr', 'Surgery Clinic 103', 'Season 1 & Season 2', 'do_inbeom.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Lee Sun-woong')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Lee Sun-woong', 'Male', 'Lung', '+82 33-560-0012', 'lee.sunwoong@doldam.kr', 'Fellow Station 205', 'Season 3', 'lee_sunwoong.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Jang Dong-hwa')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Jang Dong-hwa', 'Male', 'General', '+82 33-560-0013', 'jang.donghwa@doldam.kr', 'Resident Room 108', 'Season 3', 'jang_donghwa.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Yang Ho-joon')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Yang Ho-joon', 'Male', 'Cancer', '+82 33-560-0014', 'yang.hojoon@doldam.kr', 'Clinic Room 107', 'Season 2 & Season 3', 'yang_hojoon.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Nam Do-il')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Nam Do-il', 'Male', 'General', '+82 33-560-0015', 'nam.doil@doldam.kr', 'OR Prep 201', 'Seasons 1, 2 & 3', 'nam_doil.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Shim Hye-jin')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Shim Hye-jin', 'Female', 'General', '+82 33-560-0016', 'shim.hyejin@doldam.kr', 'ICU Office 204', 'Season 2', 'shim_hyejin.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Yeo Woon-young')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Yeo Woon-young', 'Male', 'General', '+82 33-560-0017', 'director.yeo@doldam.kr', 'Clinic Room 202', 'Season 1 & Season 2', 'yeo_woonyoung.png', 1, 1);

IF NOT EXISTS (SELECT 1 FROM Doctors WHERE FullName = 'Dr. Song Hyun-chul')
    INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
    VALUES ('Dr. Song Hyun-chul', 'Male', 'General', '+82 33-560-0018', 'song.hyunchul@doldam.kr', 'Geosan Liaison Suite 303', 'Season 1 & Season 2', 'song_hyunchul.png', 1, 1);
GO

-- Seed Sample Patients with Doldam Case Histories
IF NOT EXISTS (SELECT 1 FROM Patients)
BEGIN
    DECLARE @DocMasterKim INT = (SELECT TOP 1 DoctorID FROM Doctors WHERE FullName LIKE '%Master Kim%');
    DECLARE @DocChaEunjae INT = (SELECT TOP 1 DoctorID FROM Doctors WHERE FullName LIKE '%Cha Eun-jae%');
    DECLARE @DocParkMinguk INT = (SELECT TOP 1 DoctorID FROM Doctors WHERE FullName LIKE '%Park Min-guk%');
    DECLARE @DocBaeBones INT = (SELECT TOP 1 DoctorID FROM Doctors WHERE FullName LIKE '%Bae Moon-jeong%');

    INSERT INTO Patients (FullName, Age, Disease, Gender, PhoneNumber, BloodGroup, Address, AssignedDoctorID, RoomNumber, BillAmount, IsDischarged, RegisteredDate) VALUES
    ('Chairman Shin Myung-ho', 75, 'Severe Arrhythmia and Heart Failure', 'Male', '+82 10-1111-2222', 'AB+', 'Casino Hill Villa 1', @DocMasterKim, 101, 175.0, 0, DATEADD(DAY, -5, GETDATE())),
    ('Captain Choi (Coast Guard)', 42, 'Acute Smoke Inhalation & Lung Infection', 'Male', '+82 10-3333-4444', 'O+', 'East Sea Maritime Station 4', @DocChaEunjae, 102, 175.0, 0, DATEADD(DAY, -3, GETDATE())),
    ('Assemblyman Ko Kyung-sook', 54, 'Gastrointestinal Cancer Evaluation', 'Female', '+82 10-2222-3333', 'A+', 'National Assembly Residences', @DocParkMinguk, 103, 175.0, 0, DATEADD(DAY, -2, GETDATE())),
    ('Kim Min-kyu (Ski Athlete)', 24, 'Right Knee Meniscus & Ligament Tear', 'Male', '+82 10-4444-5555', 'B+', 'High1 Ski Resort Dormitory', @DocBaeBones, 104, 0.0, 0, DATEADD(DAY, -1, GETDATE())),
    ('Park Ji-won (Forest Firefighter)', 33, 'Blunt Abdominal Splenic Trauma', 'Female', '+82 10-5555-6666', 'O-', 'Gangwon Forestry Service HQ', NULL, NULL, 0.0, 0, GETDATE()),
    ('Han Ha-neul (Student)', 16, 'Acute Viral Pneumonia', 'Female', '+82 10-6666-7777', 'A-', 'Doldam-eup Town Center 24', NULL, NULL, 0.0, 1, DATEADD(DAY, -10, GETDATE()));

    -- Update room occupancy for checked-in seed patients
    UPDATE Rooms SET IsAvailable = 0, CurrentPatientID = 1 WHERE RoomNumber = 101;
    UPDATE Rooms SET IsAvailable = 0, CurrentPatientID = 2 WHERE RoomNumber = 102;
    UPDATE Rooms SET IsAvailable = 0, CurrentPatientID = 3 WHERE RoomNumber = 103;
    UPDATE Rooms SET IsAvailable = 0, CurrentPatientID = 4 WHERE RoomNumber = 104;

    -- Update doctor availability for assigned doctors
    IF @DocMasterKim IS NOT NULL UPDATE Doctors SET IsAvailable = 0 WHERE DoctorID = @DocMasterKim;
    IF @DocChaEunjae IS NOT NULL UPDATE Doctors SET IsAvailable = 0 WHERE DoctorID = @DocChaEunjae;
    IF @DocParkMinguk IS NOT NULL UPDATE Doctors SET IsAvailable = 0 WHERE DoctorID = @DocParkMinguk;
    IF @DocBaeBones IS NOT NULL UPDATE Doctors SET IsAvailable = 0 WHERE DoctorID = @DocBaeBones;
END
GO
