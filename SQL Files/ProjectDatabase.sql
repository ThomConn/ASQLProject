CREATE DATABASE FogLampAssemblyCT;




CREATE TABLE Parts
(
PartID INT,
PartName nvarchar(255),
RefillAmount INT
);

CREATE TABLE EmployeeTypes
(
EmployeeType nvarchar(255),
AvgBuildTime INT,
SkillVariance DEC,
DefectRate DEC
);

CREATE TABLE Bins
(
BinID INT,
PartID INT,
);

CREATE TABLE Employees
(
EmployeeID INT,
EmployeeType nvarchar(255),
FirstName nvarchar(255),
LastName nvarchar(255)
);

CREATE TABLE Workstation
(
WorkstationID INT,
EmployeID INT,
Bin1ID INT,
Bin2ID INT,
Bin3ID INT,
Bin4ID INT,
Bin5ID INT,
Bin6ID INT
);
