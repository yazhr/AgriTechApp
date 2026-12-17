/* AgriTech sample records. Run 01_CreateTables.sql first. */
USE AgriTechDB;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Farmer)
BEGIN
	INSERT INTO dbo.Farmer (FarmerName, Phone, Address) VALUES
	('Arun Kumar', '9876500001', 'Pollachi'),
	('Bala Kumar', '9876500002', 'Coimbatore'),
	('Chitra Devi', '9876500003', 'Tiruppur'),
	('Dinesh Raj', '9876500004', 'Erode'),
	('Elango M', '9876500005', 'Udumalpet');

	INSERT INTO dbo.Plot (FarmerID, PlotName, AreaInAcres, Location) VALUES
	(1, 'North Field', 2.50, 'Pollachi'),
	(2, 'South Field', 3.00, 'Coimbatore'),
	(3, 'East Field', 1.50, 'Tiruppur'),
	(4, 'West Field', 4.00, 'Erode'),
	(5, 'Main Field', 2.00, 'Udumalpet');

	INSERT INTO dbo.Crop (CropName, CropType) VALUES
	('Tomato', 'Vegetable'),
	('Coconut', 'Plantation'),
	('Banana', 'Fruit'),
	('Maize', 'Cereal'),
	('Onion', 'Vegetable');

	INSERT INTO dbo.CropCycle (PlotID, CropID, StartDate, ExpectedHarvestDate, ActualHarvestDate, HarvestedQuantity, Status) VALUES
	(1, 1, '2025-01-01', '2025-04-01', '2025-04-01', 100, 'Harvested'),
	(2, 2, '2025-01-05', '2025-06-05', '2025-06-05', 150, 'Harvested'),
	(3, 3, '2025-02-01', '2025-05-01', '2025-05-01', 120, 'Harvested'),
	(4, 4, '2025-02-10', '2025-06-10', '2025-06-10', 200, 'Harvested'),
	(5, 5, '2025-03-01', '2025-06-01', '2025-06-01', 90, 'Harvested');

	INSERT INTO dbo.Input (InputName, InputType, IsRestricted) VALUES
	('Organic Compost', 'Fertilizer', 0),
	('Urea', 'Fertilizer', 0),
	('Neem Oil', 'Pesticide', 0),
	('Chemical Pesticide X', 'Pesticide', 1),
	('Tomato Seeds', 'Seeds', 0);

	INSERT INTO dbo.InputUsage (CycleID, InputID, Quantity, Cost, UsageDate) VALUES
	(1, 1, 20, 1000, '2025-01-10'), (1, 2, 10, 500, '2025-01-20'), (1, 5, 5, 300, '2025-01-05'),
	(2, 1, 30, 1500, '2025-01-15'), (2, 2, 15, 750, '2025-02-01'), (2, 3, 5, 400, '2025-02-10'),
	(3, 1, 25, 1250, '2025-02-10'), (3, 3, 5, 350, '2025-03-01'), (3, 5, 4, 250, '2025-02-05'),
	(4, 2, 40, 2000, '2025-03-01'), (4, 3, 8, 600, '2025-04-01'), (4, 1, 30, 1500, '2025-02-20'),
	(5, 1, 15, 750, '2025-03-10'), (5, 2, 10, 500, '2025-04-01'), (5, 3, 4, 300, '2025-04-10');

	INSERT INTO dbo.ProduceLot (CycleID, QuantityListed, QuantityAvailable, ReservePrice, LotDate) VALUES
	(1, 100, 100, 20, '2025-04-02'),
	(2, 150, 150, 15, '2025-06-06'),
	(3, 120, 120, 25, '2025-05-02'),
	(4, 200, 200, 18, '2025-06-11'),
	(5, 90, 90, 30, '2025-06-02');

	INSERT INTO dbo.Buyer (BuyerName, Phone, Address) VALUES
	('Fresh Mart', '9000000001', 'Coimbatore'),
	('Green Market', '9000000002', 'Pollachi'),
	('Agri Traders', '9000000003', 'Tiruppur'),
	('City Wholesale', '9000000004', 'Erode'),
	('Farm Direct', '9000000005', 'Udumalpet');

	INSERT INTO dbo.Sale (LotID, BuyerID, QuantitySold, SalePrice, CommissionRate, SaleDate) VALUES
	(1, 1, 10, 25, 2, '2025-04-03'), (1, 2, 10, 24, 2, '2025-04-04'), (1, 3, 10, 26, 2, '2025-04-05'),
	(2, 2, 10, 18, 2, '2025-06-07'), (2, 3, 10, 19, 2, '2025-06-08'), (2, 4, 10, 20, 2, '2025-06-09'),
	(3, 1, 10, 30, 2, '2025-05-03'), (3, 4, 10, 29, 2, '2025-05-04'), (3, 5, 10, 32, 2, '2025-05-05'),
	(4, 1, 10, 22, 2, '2025-06-12'), (4, 2, 10, 23, 2, '2025-06-13'), (4, 5, 10, 24, 2, '2025-06-14'),
	(5, 2, 10, 35, 2, '2025-06-03'), (5, 3, 10, 34, 2, '2025-06-04'), (5, 4, 10, 36, 2, '2025-06-05');

	UPDATE PL
	SET QuantityAvailable = PL.QuantityListed - ISNULL(S.TotalSold, 0)
	FROM dbo.ProduceLot PL
	LEFT JOIN (SELECT LotID, SUM(QuantitySold) AS TotalSold FROM dbo.Sale GROUP BY LotID) S
		ON PL.LotID = S.LotID;

	PRINT 'Sample data inserted.';
END
ELSE
BEGIN
	PRINT 'Sample data already exists; insertion skipped.';
END;
GO
