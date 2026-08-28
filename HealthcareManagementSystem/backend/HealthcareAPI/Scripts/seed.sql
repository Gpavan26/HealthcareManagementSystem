-- Default demo accounts for Healthcare Management System
-- Password for ALL accounts below: Test@123
USE healthcare_db;

INSERT INTO Users (FullName, Email, PasswordHash, RoleId, IsActive)
VALUES ('Dr. Alan Roy', 'doctor@test.com', '$2b$11$6l0wOcZwUozIAvbsrquIVOi7E8WcxHE9GpqecyjXziZp129yE1PnC',
        (SELECT RoleId FROM Roles WHERE RoleName = 'Doctor'), 1);
INSERT INTO Doctors (UserId, Specialization, LicenseNumber)
VALUES (LAST_INSERT_ID(), 'General Medicine', 'DOC-0001');

INSERT INTO Users (FullName, Email, PasswordHash, RoleId, IsActive)
VALUES ('Priya Sharma', 'patient@test.com', '$2b$11$6l0wOcZwUozIAvbsrquIVOi7E8WcxHE9GpqecyjXziZp129yE1PnC',
        (SELECT RoleId FROM Roles WHERE RoleName = 'Patient'), 1);
INSERT INTO Patients (UserId, DateOfBirth, Gender, Address)
VALUES (LAST_INSERT_ID(), '1995-06-15', 'Female', 'Hyderabad');

INSERT INTO Users (FullName, Email, PasswordHash, RoleId, IsActive)
VALUES ('Nurse Kavya', 'nurse@test.com', '$2b$11$6l0wOcZwUozIAvbsrquIVOi7E8WcxHE9GpqecyjXziZp129yE1PnC',
        (SELECT RoleId FROM Roles WHERE RoleName = 'Nurse'), 1);
INSERT INTO Nurses (UserId, Department)
VALUES (LAST_INSERT_ID(), 'General Ward');

INSERT INTO Users (FullName, Email, PasswordHash, RoleId, IsActive)
VALUES ('City Pharmacy', 'pharmacy@test.com', '$2b$11$6l0wOcZwUozIAvbsrquIVOi7E8WcxHE9GpqecyjXziZp129yE1PnC',
        (SELECT RoleId FROM Roles WHERE RoleName = 'Pharmacy'), 1);
INSERT INTO Pharmacies (UserId, PharmacyName, LicenseNumber)
VALUES (LAST_INSERT_ID(), 'City Pharmacy', 'PH-0001');
