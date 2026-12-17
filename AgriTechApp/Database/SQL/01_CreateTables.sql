/* AgriTech SQL Server schema: creates the database and all nine tables. */
IF DB_ID('AgriTechDB') IS NULL
	CREATE DATABASE AgriTechDB;
GO
USE AgriTechDB;
GO

IF OBJECT_ID('dbo.Farmer', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.Farmer (
		FarmerID INT IDENTITY(1,1) PRIMARY KEY,
		FarmerName VARCHAR(100) NOT NULL,
		Phone VARCHAR(15) NOT NULL UNIQUE,
		Address VARCHAR(250) NOT NULL
	);
END;
GO

IF OBJECT_ID('dbo.Plot', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.Plot (
		PlotID INT IDENTITY(1,1) PRIMARY KEY,
		FarmerID INT NOT NULL,
		PlotName VARCHAR(100) NOT NULL,
		AreaInAcres DECIMAL(10,2) NOT NULL,
		Location VARCHAR(150) NOT NULL,
		CONSTRAINT FK_Plot_Farmer FOREIGN KEY (FarmerID) REFERENCES dbo.Farmer(FarmerID),
		CONSTRAINT UQ_Plot_Farmer_PlotName UNIQUE (FarmerID, PlotName),
		CONSTRAINT CK_Plot_Area CHECK (AreaInAcres > 0)
	);
END;
GO

IF OBJECT_ID('dbo.Crop', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.Crop (
		CropID INT IDENTITY(1,1) PRIMARY KEY,
		CropName VARCHAR(100) NOT NULL UNIQUE,
		CropType VARCHAR(100) NOT NULL
	);
END;
GO

IF OBJECT_ID('dbo.CropCycle', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.CropCycle (
		CycleID INT IDENTITY(1,1) PRIMARY KEY,
		PlotID INT NOT NULL,
		CropID INT NOT NULL,
		StartDate DATE NOT NULL,
		ExpectedHarvestDate DATE NOT NULL,
		ActualHarvestDate DATE NULL,
		HarvestedQuantity DECIMAL(12,2) NOT NULL DEFAULT 0,
		Status VARCHAR(20) NOT NULL DEFAULT 'Planned',
		CONSTRAINT FK_CropCycle_Plot FOREIGN KEY (PlotID) REFERENCES dbo.Plot(PlotID),
		CONSTRAINT FK_CropCycle_Crop FOREIGN KEY (CropID) REFERENCES dbo.Crop(CropID),
		CONSTRAINT CK_CropCycle_Dates CHECK (ExpectedHarvestDate > StartDate),
		CONSTRAINT CK_CropCycle_Harvest CHECK (HarvestedQuantity >= 0),
		CONSTRAINT CK_CropCycle_Status CHECK (Status IN ('Planned', 'Sown', 'Harvested', 'Sold'))
	);
END;
GO

IF OBJECT_ID('dbo.Input', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.Input (
		InputID INT IDENTITY(1,1) PRIMARY KEY,
		InputName VARCHAR(100) NOT NULL,
		InputType VARCHAR(50) NOT NULL,
		IsRestricted BIT NOT NULL DEFAULT 0,
		CONSTRAINT UQ_Input_Name_Type UNIQUE (InputName, InputType)
	);
END;
GO

IF OBJECT_ID('dbo.InputUsage', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.InputUsage (
		UsageID INT IDENTITY(1,1) PRIMARY KEY,
		CycleID INT NOT NULL,
		InputID INT NOT NULL,
		Quantity DECIMAL(12,2) NOT NULL,
		Cost DECIMAL(12,2) NOT NULL,
		UsageDate DATE NOT NULL,
		CONSTRAINT FK_InputUsage_CropCycle FOREIGN KEY (CycleID) REFERENCES dbo.CropCycle(CycleID),
		CONSTRAINT FK_InputUsage_Input FOREIGN KEY (InputID) REFERENCES dbo.Input(InputID),
		CONSTRAINT CK_InputUsage_Quantity CHECK (Quantity > 0),
		CONSTRAINT CK_InputUsage_Cost CHECK (Cost >= 0)
	);
END;
GO

IF OBJECT_ID('dbo.ProduceLot', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.ProduceLot (
		LotID INT IDENTITY(1,1) PRIMARY KEY,
		CycleID INT NOT NULL,
		QuantityListed DECIMAL(12,2) NOT NULL,
		QuantityAvailable DECIMAL(12,2) NOT NULL,
		ReservePrice DECIMAL(12,2) NOT NULL,
		LotDate DATE NOT NULL,
		CONSTRAINT FK_ProduceLot_CropCycle FOREIGN KEY (CycleID) REFERENCES dbo.CropCycle(CycleID),
		CONSTRAINT CK_ProduceLot_Quantity CHECK (QuantityListed > 0 AND QuantityAvailable >= 0 AND QuantityAvailable <= QuantityListed),
		CONSTRAINT CK_ProduceLot_ReservePrice CHECK (ReservePrice >= 0)
	);
END;
GO

IF OBJECT_ID('dbo.Buyer', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.Buyer (
		BuyerID INT IDENTITY(1,1) PRIMARY KEY,
		BuyerName VARCHAR(100) NOT NULL,
		Phone VARCHAR(15) NOT NULL UNIQUE,
		Address VARCHAR(250) NOT NULL
	);
END;
GO

IF OBJECT_ID('dbo.Sale', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.Sale (
		SaleID INT IDENTITY(1,1) PRIMARY KEY,
		LotID INT NOT NULL,
		BuyerID INT NOT NULL,
		QuantitySold DECIMAL(12,2) NOT NULL,
		SalePrice DECIMAL(12,2) NOT NULL,
		CommissionRate DECIMAL(5,2) NOT NULL DEFAULT 0,
		SaleDate DATE NOT NULL,
		CONSTRAINT FK_Sale_ProduceLot FOREIGN KEY (LotID) REFERENCES dbo.ProduceLot(LotID),
		CONSTRAINT FK_Sale_Buyer FOREIGN KEY (BuyerID) REFERENCES dbo.Buyer(BuyerID),
		CONSTRAINT CK_Sale_Quantity CHECK (QuantitySold > 0),
		CONSTRAINT CK_Sale_Price CHECK (SalePrice >= 0),
		CONSTRAINT CK_Sale_Commission CHECK (CommissionRate BETWEEN 0 AND 100)
	);
END;
GO

PRINT 'All nine AgriTech tables are ready.';
GO
