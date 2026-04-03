USE "FogLampAssemblyCT"
GO

CREATE TABLE ConfigTable(
WorkstationID INT PRIMARY KEY,
WorkHours INT NOT NULL,
WorkMinutes INT NOT NULL,
EmployeeType varchar(255) NOT NULL,
CONSTRAINT chk_EmpType2 CHECK (EmployeeType IN ('Rookie' , 'Normal' , 'Super')),
HarnessQuant INT DEFAULT 55
CONSTRAINT chk_HarCheck CHECK (HarnessQuant > 5),
ReflectorQuant INT DEFAULT 35
CONSTRAINT chk_RefCheck CHECK (ReflectorQuant > 5),
HousingQuant INT DEFAULT 24
CONSTRAINT chk_HouCheck CHECK (HousingQuant > 5),
LensQuant INT DEFAULT 40
CONSTRAINT chk_LenCheck CHECK (LensQuant > 5),
BulbQuant INT DEFAULT 60
CONSTRAINT chk_BulCheck CHECK (BulbQuant > 5),
BezelQuant INT DEFAULT 75
CONSTRAINT chk_BezCheck CHECK (BezelQuant > 5),
);