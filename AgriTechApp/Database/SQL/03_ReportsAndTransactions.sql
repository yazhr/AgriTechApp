/* AgriTech report view, report queries, and transaction examples. Run after the schema and sample data scripts. */
USE AgriTechDB;
GO

CREATE OR ALTER VIEW dbo.vw_CropCycleFinancialSummary
AS
SELECT
	CC.CycleID,
	C.CropName,
	P.PlotName,
	P.AreaInAcres,
	CC.HarvestedQuantity,
	ISNULL(IC.TotalInputCost, 0) AS TotalInputCost,
	ISNULL(SR.GrossRevenue, 0) AS GrossRevenue,
	ISNULL(SR.TotalCommission, 0) AS TotalCommission,
	ISNULL(SR.GrossRevenue, 0) - ISNULL(SR.TotalCommission, 0) AS NetRevenue,
	ISNULL(SR.GrossRevenue, 0) - ISNULL(SR.TotalCommission, 0) - ISNULL(IC.TotalInputCost, 0) AS Profit
FROM dbo.CropCycle CC
INNER JOIN dbo.Crop C ON CC.CropID = C.CropID
INNER JOIN dbo.Plot P ON CC.PlotID = P.PlotID
LEFT JOIN (SELECT CycleID, SUM(Cost) AS TotalInputCost FROM dbo.InputUsage GROUP BY CycleID) IC
	ON CC.CycleID = IC.CycleID
LEFT JOIN (
	SELECT PL.CycleID,
		SUM(S.QuantitySold * S.SalePrice) AS GrossRevenue,
		SUM(S.QuantitySold * S.SalePrice * S.CommissionRate / 100.0) AS TotalCommission
	FROM dbo.Sale S
	INNER JOIN dbo.ProduceLot PL ON S.LotID = PL.LotID
	GROUP BY PL.CycleID
) SR ON CC.CycleID = SR.CycleID;
GO

-- Demonstrate a multi-table operation with commit; the date guard makes reruns safe.
BEGIN TRY
	BEGIN TRANSACTION;
	DECLARE @TransactionLotID INT = 1,
			@TransactionBuyerID INT = 1,
			@TransactionQuantity DECIMAL(12,2) = 1,
			@TransactionPrice DECIMAL(12,2) = 25,
			@TransactionCommission DECIMAL(5,2) = 2;

	IF NOT EXISTS (SELECT 1 FROM dbo.Sale WHERE LotID = @TransactionLotID AND BuyerID = @TransactionBuyerID AND SaleDate = '2025-04-06')
	BEGIN
		IF NOT EXISTS (SELECT 1 FROM dbo.ProduceLot WHERE LotID = @TransactionLotID AND QuantityAvailable >= @TransactionQuantity AND ReservePrice <= @TransactionPrice)
			THROW 50001, 'Insufficient quantity or sale price is below reserve price.', 1;

		INSERT INTO dbo.Sale (LotID, BuyerID, QuantitySold, SalePrice, CommissionRate, SaleDate)
		VALUES (@TransactionLotID, @TransactionBuyerID, @TransactionQuantity, @TransactionPrice, @TransactionCommission, '2025-04-06');

		UPDATE dbo.ProduceLot
		SET QuantityAvailable = QuantityAvailable - @TransactionQuantity
		WHERE LotID = @TransactionLotID;
	END;
	COMMIT TRANSACTION;
	PRINT 'Sale and inventory transaction committed.';
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
	THROW;
END CATCH;
GO

-- Demonstrate rollback without retaining the temporary changes.
BEGIN TRANSACTION;
UPDATE dbo.Farmer SET Address = 'Temporary Test Address' WHERE FarmerID = 1;
UPDATE dbo.Buyer SET Address = 'Temporary Test Address' WHERE BuyerID = 1;
ROLLBACK TRANSACTION;
GO

-- R1: yield per acre per crop.
SELECT C.CropName,
	   SUM(CC.HarvestedQuantity) AS TotalYield,
	   SUM(P.AreaInAcres) AS TotalArea,
	   CAST(SUM(CC.HarvestedQuantity) / NULLIF(SUM(P.AreaInAcres), 0) AS DECIMAL(12,2)) AS YieldPerAcre
FROM dbo.CropCycle CC
INNER JOIN dbo.Crop C ON CC.CropID = C.CropID
INNER JOIN dbo.Plot P ON CC.PlotID = P.PlotID
GROUP BY C.CropName
ORDER BY YieldPerAcre DESC;
GO

-- R2: cost versus revenue per crop cycle.
SELECT CycleID, CropName, TotalInputCost, GrossRevenue, TotalCommission, NetRevenue, Profit
FROM dbo.vw_CropCycleFinancialSummary
ORDER BY CycleID;
GO

-- R3: most profitable crops.
SELECT CropName,
	   SUM(TotalInputCost) AS TotalCost,
	   SUM(GrossRevenue) AS TotalRevenue,
	   SUM(TotalCommission) AS TotalCommission,
	   SUM(Profit) AS TotalProfit
FROM dbo.vw_CropCycleFinancialSummary
GROUP BY CropName
ORDER BY TotalProfit DESC;
GO

-- Optional market insight: quantity-weighted average price and highest-price buyer per crop.
WITH CropSales AS (
    SELECT C.CropID, C.CropName, S.SalePrice, S.QuantitySold, B.BuyerName,
           ROW_NUMBER() OVER (PARTITION BY C.CropID ORDER BY S.SalePrice DESC, S.SaleDate DESC, S.SaleID DESC) AS PriceRank
    FROM dbo.Sale S
    INNER JOIN dbo.ProduceLot PL ON PL.LotID = S.LotID
    INNER JOIN dbo.CropCycle CC ON CC.CycleID = PL.CycleID
    INNER JOIN dbo.Crop C ON C.CropID = CC.CropID
    INNER JOIN dbo.Buyer B ON B.BuyerID = S.BuyerID
), CropPriceSummary AS (
    SELECT CropID, CropName,
           SUM(SalePrice * QuantitySold) / NULLIF(SUM(QuantitySold), 0) AS AverageSalePrice,
           MAX(SalePrice) AS HighestSalePrice,
           SUM(QuantitySold) AS TotalQuantitySold
    FROM CropSales
    GROUP BY CropID, CropName
)
SELECT Summary.CropName, CAST(Summary.AverageSalePrice AS DECIMAL(12,2)) AS AverageSalePrice,
       Summary.HighestSalePrice, HighestSale.BuyerName AS HighestPriceBuyerName, Summary.TotalQuantitySold
FROM CropPriceSummary Summary
INNER JOIN CropSales HighestSale ON HighestSale.CropID = Summary.CropID AND HighestSale.PriceRank = 1
ORDER BY Summary.CropName;
GO
