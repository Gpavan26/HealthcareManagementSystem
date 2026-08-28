-- Healthcare Management System - MySQL Schema (raw ADO.NET, no ORM)
CREATE DATABASE IF NOT EXISTS healthcare_db;
USE healthcare_db;

CREATE TABLE Roles (
    RoleId INT AUTO_INCREMENT PRIMARY KEY,
    RoleName VARCHAR(50) NOT NULL UNIQUE
);

INSERT INTO Roles (RoleName) VALUES ('Doctor'),('Patient'),('Nurse'),('Pharmacy'),('Admin');

CREATE TABLE Users (
    UserId INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(150) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    RoleId INT NOT NULL,
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

CREATE TABLE Doctors (
    DoctorId INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    Specialization VARCHAR(150),
    LicenseNumber VARCHAR(100),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE TABLE Patients (
    PatientId INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    DateOfBirth DATE,
    Gender VARCHAR(20),
    Address VARCHAR(255),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE TABLE Nurses (
    NurseId INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    Department VARCHAR(100),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE TABLE Pharmacies (
    PharmacyId INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    PharmacyName VARCHAR(150),
    LicenseNumber VARCHAR(100),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE TABLE Appointments (
    AppointmentId INT AUTO_INCREMENT PRIMARY KEY,
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    AppointmentDate DATETIME NOT NULL,
    Status VARCHAR(30) DEFAULT 'Scheduled',
    Reason VARCHAR(255),
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId),
    FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId)
);

CREATE TABLE Prescriptions (
    PrescriptionId INT AUTO_INCREMENT PRIMARY KEY,
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    MedicationName VARCHAR(150) NOT NULL,
    Dosage VARCHAR(100),
    Instructions VARCHAR(255),
    Status VARCHAR(30) DEFAULT 'Pending',
    PharmacyId INT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FulfilledAt DATETIME NULL,
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId),
    FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId),
    FOREIGN KEY (PharmacyId) REFERENCES Pharmacies(PharmacyId)
);

CREATE TABLE LabOrders (
    LabOrderId INT AUTO_INCREMENT PRIMARY KEY,
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    TestName VARCHAR(150) NOT NULL,
    Status VARCHAR(30) DEFAULT 'Ordered',
    ResultText VARCHAR(1000) NULL,
    OrderedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    CompletedAt DATETIME NULL,
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId),
    FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId)
);

CREATE TABLE Vitals (
    VitalId INT AUTO_INCREMENT PRIMARY KEY,
    PatientId INT NOT NULL,
    NurseId INT NOT NULL,
    HeartRate INT,
    BloodPressure VARCHAR(20),
    Temperature DECIMAL(4,1),
    OxygenSaturation INT,
    RecordedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId),
    FOREIGN KEY (NurseId) REFERENCES Nurses(NurseId)
);

CREATE TABLE InventoryItems (
    InventoryItemId INT AUTO_INCREMENT PRIMARY KEY,
    PharmacyId INT NOT NULL,
    MedicationName VARCHAR(150) NOT NULL,
    QuantityOnHand INT DEFAULT 0,
    ReorderLevel INT DEFAULT 10,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (PharmacyId) REFERENCES Pharmacies(PharmacyId)
);

CREATE TABLE AuditLogs (
    AuditLogId BIGINT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NULL,
    Action VARCHAR(100) NOT NULL,
    EntityName VARCHAR(100),
    EntityId VARCHAR(50),
    Details VARCHAR(1000),
    IpAddress VARCHAR(50),
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);
