USE master
GO

IF exists (SELECT * FROM sysdatabases WHERE NAME = 'FogLampAssemblyCT')
	DROP DATABASE FogLampAssemblyCT

CREATE DATABASE FogLampAssemblyCT
GO

USE "FogLampAssemblyCT"
GO

CREATE TABLE Parts
(
PartID INT PRIMARY KEY,
PartName nvarchar(255) NOT NULL,
RefillAmount INT NOT NULL
);

CREATE TABLE EmployeeTypes
(
EmployeeType nvarchar(255) PRIMARY KEY
CONSTRAINT chk_EmpType CHECK (EmployeeType IN ('Rookie' , 'Normal' , 'Super')),
AvgBuildTime INT NOT NULL,
SkillVariance DEC NOT NULL,
DefectRate DEC NOT NULL
);

CREATE TABLE Bins
(
BinID INT PRIMARY KEY,
PartID INT FOREIGN KEY
REFERENCES "Parts" ("PartID"),
Quantity INT
);

CREATE TABLE Employees
(
EmployeeID INT PRIMARY KEY,
EmployeeType nvarchar(255) FOREIGN KEY
REFERENCES "EmployeeTypes" ("EmployeeType"),
FirstName nvarchar(255),
LastName nvarchar(255)
);

CREATE TABLE Workstation
(
WorkstationID INT PRIMARY KEY,
EmployeeID INT UNIQUE FOREIGN KEY
REFERENCES "Employees" ("EmployeeID"),
HarnessBinID INT UNIQUE FOREIGN KEY
REFERENCES "Bins" ("BinID"),
ReflectorBinID INT UNIQUE FOREIGN KEY
REFERENCES "Bins" ("BinID"),
HousingBinID INT UNIQUE FOREIGN KEY
REFERENCES "Bins" ("BinID"),
LensBinID INT UNIQUE FOREIGN KEY
REFERENCES "Bins" ("BinID"),
BulbBinID INT UNIQUE FOREIGN KEY
REFERENCES "Bins" ("BinID"),
BezelBinID INT UNIQUE FOREIGN KEY
REFERENCES "Bins" ("BinID"),
OrdersComplete INT ,
OrdersFailed INT
);
