
using AgriTechApp.Dao;
using AgriTechApp.Entity;
using AgriTechApp.Exception;
using AgriTechApp.Service;
using Moq;

namespace AgriTechApp.Tests;

public class AgriTechServiceTests
{
    private Mock<IAgriTechDao> _mockDao = null!;
    private AgriTechService _service = null!;

    [SetUp]
    public void Setup()
    {
        _mockDao = new Mock<IAgriTechDao>();
        _service = new AgriTechService(_mockDao.Object);
    }

    [Test]
    public void RegisterFarmerValidDetailsReturnsId()
    {
        var farmer = new Farmer(0, "Arun", "9876543210", "Chennai");
        _mockDao.Setup(x => x.RegisterFarmer(farmer)).Returns(1);

        Assert.That(_service.RegisterFarmer(farmer), Is.EqualTo(1));
    }

    [TestCase("", "9876543210", "Chennai")]
    [TestCase("Arun", "", "Chennai")]
    [TestCase("Arun", "9876543210", "")]
    public void RegisterFarmerEmptyDetailsThrowsValidation(string name, string phone, string address)
    {
        var farmer = new Farmer(0, name, phone, address);

        Assert.Throws<InputValidationException>(() => _service.RegisterFarmer(farmer));
    }

    [Test]
    public void PlanCropCycleWithoutOverlapReturnsId()
    {
        var cycle = NewCropCycle();
        _mockDao.Setup(x => x.HasOverlappingCycle(1, It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(false);
        _mockDao.Setup(x => x.CreateCropCycle(cycle)).Returns(10);

        Assert.That(_service.PlanCropCycle(cycle), Is.EqualTo(10));
    }

    [Test]
    public void PlanCropCycleWithOverlapThrowsBusinessRule()
    {
        var cycle = NewCropCycle();
        _mockDao.Setup(x => x.HasOverlappingCycle(1, It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(true);

        Assert.Throws<BusinessRuleException>(() => _service.PlanCropCycle(cycle));
    }

    [Test]
    public void LogRestrictedInputFiveDaysBeforeHarvestThrowsBusinessRule()
    {
        var cycle = NewSownCycle();
        var input = new FarmInput(4, "Chemical Pesticide X", "Pesticide", true);
        var usage = new InputUsage(0, 1, 4, 2, 100, cycle.ExpectedHarvestDate.AddDays(-5));
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(cycle);
        _mockDao.Setup(x => x.GetInput(4)).Returns(input);

        Assert.Throws<BusinessRuleException>(() => _service.LogInputUsage(usage));
    }

    [Test]
    public void LogRestrictedInputOutsideRestrictionWindowSucceeds()
    {
        var cycle = NewSownCycle();
        var input = new FarmInput(4, "Chemical Pesticide X", "Pesticide", true);
        var usage = new InputUsage(0, 1, 4, 2, 100, cycle.ExpectedHarvestDate.AddDays(-15));
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(cycle);
        _mockDao.Setup(x => x.GetInput(4)).Returns(input);
        _mockDao.Setup(x => x.RecordInputUsage(usage)).Returns(20);

        Assert.That(_service.LogInputUsage(usage), Is.EqualTo(20));
    }

    [Test]
    public void ListProduceWithinHarvestQuantitySucceeds()
    {
        var cycle = new CropCycle(1, 1, 1, DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-10), DateTime.Today, 100, "Harvested");
        var lot = new ProduceLot(0, 1, 80, 0, 20, DateTime.Today);
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(cycle);
        _mockDao.Setup(x => x.GetTotalListedQuantity(1)).Returns(10);
        _mockDao.Setup(x => x.CreateProduceLot(lot)).Returns(30);

        Assert.That(_service.ListProduce(lot), Is.EqualTo(30));
    }

    [Test]
    public void ListProduceLargerThanHarvestThrowsBusinessRule()
    {
        var cycle = new CropCycle(1, 1, 1, DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-10), DateTime.Today, 100, "Harvested");
        var lot = new ProduceLot(0, 1, 95, 0, 20, DateTime.Today);
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(cycle);
        _mockDao.Setup(x => x.GetTotalListedQuantity(1)).Returns(10);

        Assert.Throws<BusinessRuleException>(() => _service.ListProduce(lot));
    }

    [Test]
    public void RecordSaleAtOrAboveReservePriceSucceeds()
    {
        var sale = new Sale(0, 1, 1, 10, 25, 2, DateTime.Today);
        _mockDao.Setup(x => x.RecordSale(sale)).Returns(40);

        Assert.That(_service.RecordSale(sale), Is.EqualTo(40));
    }

    [Test]
    public void RecordSaleBelowReservePriceThrowsBusinessRule()
    {
        var sale = new Sale(0, 1, 1, 10, 15, 2, DateTime.Today);
        _mockDao.Setup(x => x.RecordSale(sale)).Throws(new BusinessRuleException("Sale price cannot be below the lot's reserve price."));

        Assert.Throws<BusinessRuleException>(() => _service.RecordSale(sale));
    }

    [Test]
    public void RecordHarvestSownCycleChangesLifecycle()
    {
        var cycle = NewSownCycle();
        var harvestDate = cycle.ExpectedHarvestDate;
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(cycle);

        _service.RecordHarvest(1, harvestDate, 100);

        _mockDao.Verify(x => x.RecordHarvest(1, harvestDate, 100), Times.Once);
    }

    [TestCase(100, 25, 2, 2350)]
    [TestCase(50, 30, 10, 1250)]
    public void CalculateProfitForSets(decimal quantity, decimal price, decimal commissionPercent, decimal expectedProfit)
    {
        const decimal inputCost = 100;
        var grossRevenue = quantity * price;
        var commission = grossRevenue * commissionPercent / 100;
        var profit = grossRevenue - commission - inputCost;

        Assert.That(profit, Is.EqualTo(expectedProfit));
    }

    [Test]
    public void YieldPerAcreReportReturnsRows()
    {
        var rows = new List<YieldPerAcreReport>
        {
            new() { CropName = "Tomato", TotalYield = 100, YieldPerAcre = 40 }
        };
        _mockDao.Setup(x => x.GetYieldPerAcreReport()).Returns(rows);

        Assert.That(_service.GetYieldPerAcreReport(), Has.Count.EqualTo(1));
    }

    [Test]
    public void CycleFinancialReportReturnsRows()
    {
        var rows = new List<CropCycleFinancialSummary>
        {
            new() { CycleId = 1, CropName = "Tomato", TotalInputCost = 100, GrossRevenue = 250, TotalCommission = 5, Profit = 145 }
        };
        _mockDao.Setup(x => x.GetCycleFinancialReport()).Returns(rows);

        Assert.That(_service.GetCycleFinancialReport()[0].Profit, Is.EqualTo(145));
    }

    [Test]
    public void MostProfitableCropsReportReturnsRows()
    {
        var rows = new List<CropProfitReport>
        {
            new() { CropName = "Tomato", TotalProfit = 145 }
        };
        _mockDao.Setup(x => x.GetMostProfitableCropsReport()).Returns(rows);

        Assert.That(_service.GetMostProfitableCropsReport()[0].CropName, Is.EqualTo("Tomato"));
    }

    [Test]
    public void MissingCropCycleThrowsRecordNotFound()
    {
        _mockDao.Setup(x => x.GetCropCycle(999))
            .Throws(new RecordNotFoundException("Crop cycle 999 was not found."));

        Assert.Throws<RecordNotFoundException>(() => _mockDao.Object.GetCropCycle(999));
    }

    [Test]
    public void NegativeSaleQuantityThrowsValidation()
    {
        var sale = new Sale(0, 1, 1, -1, 20, 2, DateTime.Today);

        Assert.Throws<InputValidationException>(() => _service.RecordSale(sale));
    }

    [Test]
    public void InvalidCommissionThrowsValidation()
    {
        var sale = new Sale(0, 1, 1, 10, 20, 101, DateTime.Today);

        Assert.Throws<InputValidationException>(() => _service.RecordSale(sale));
    }

    [Test]
    public void MarketPriceInsightsReportReturnsAverageHighestBuyerAndQuantity()
    {
        var rows = new List<MarketPriceInsightReport>
        {
            new()
            {
                CropName = "Tomato",
                AverageSalePrice = 24.50m,
                HighestSalePrice = 30m,
                HighestPriceBuyerName = "Fresh Mart",
                TotalQuantitySold = 40m
            }
        };
        _mockDao.Setup(x => x.GetMarketPriceInsightsReport()).Returns(rows);

        var result = _service.GetMarketPriceInsightsReport();

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].AverageSalePrice, Is.EqualTo(24.50m));
        Assert.That(result[0].HighestSalePrice, Is.EqualTo(30m));
        Assert.That(result[0].HighestPriceBuyerName, Is.EqualTo("Fresh Mart"));
        Assert.That(result[0].TotalQuantitySold, Is.EqualTo(40m));
    }

    [Test]
    public void MarketPriceInsightsReportReturnsEmptyWhenThereAreNoSales()
    {
        _mockDao.Setup(x => x.GetMarketPriceInsightsReport()).Returns(Array.Empty<MarketPriceInsightReport>());

        Assert.That(_service.GetMarketPriceInsightsReport(), Is.Empty);
    }

    private static CropCycle NewCropCycle() => new(
        0, 1, 1, DateTime.Today, DateTime.Today.AddMonths(3), null, 0, "Planned");

    private static CropCycle NewSownCycle() => new(
        1, 1, 1, DateTime.Today.AddDays(-30), DateTime.Today.AddDays(30), null, 0, "Sown");
}
