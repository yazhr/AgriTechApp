
using AgriTechApp.Dao;
using AgriTechApp.Entity;
using AgriTechApp.Exception;
using AgriTechApp.Main;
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
    public void RegisterPlotValidDetailsReturnsId()
    {
        var plot = new Plot(0, 1, "North field", 2.5m, "Pollachi");
        _mockDao.Setup(x => x.RegisterPlot(plot)).Returns(3);

        Assert.That(_service.RegisterPlot(plot), Is.EqualTo(3));
    }

    [TestCase(0, 2.5)]
    [TestCase(1, 0)]
    [TestCase(0, 0)]
    public void RegisterPlotRejectsNonPositiveFarmerOrArea(int farmerId, decimal area)
    {
        var plot = new Plot(0, farmerId, "North field", area, "Pollachi");

        Assert.Throws<InputValidationException>(() => _service.RegisterPlot(plot));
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

        Assert.Throws<CropCycleOverlapException>(() => _service.PlanCropCycle(cycle));
        _mockDao.Verify(x => x.CreateCropCycle(It.IsAny<CropCycle>()), Times.Never);
    }

    [TestCase(0, 1, "2026-01-01", "2026-03-01")]
    [TestCase(1, 0, "2026-01-01", "2026-03-01")]
    [TestCase(1, 1, "2026-03-01", "2026-03-01")]
    public void PlanCropCycleRejectsInvalidIdsOrDateRange(int plotId, int cropId, string start, string harvest)
    {
        var cycle = new CropCycle(0, plotId, cropId, DateTime.Parse(start), DateTime.Parse(harvest), null, 0, "Planned");

        Assert.Throws<InputValidationException>(() => _service.PlanCropCycle(cycle));
        _mockDao.Verify(x => x.HasOverlappingCycle(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Never);
    }

    [Test]
    public void LogRestrictedInputFiveDaysBeforeHarvestThrowsBusinessRule()
    {
        var cycle = NewSownCycle();
        var input = new FarmInput(4, "Chemical Pesticide X", "Pesticide", true);
        var usage = new InputUsage(0, 1, 4, 2, 100, cycle.ExpectedHarvestDate.AddDays(-5));
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(cycle);
        _mockDao.Setup(x => x.GetInput(4)).Returns(input);

        Assert.Throws<RestrictedInputException>(() => _service.LogInputUsage(usage));
        _mockDao.Verify(x => x.RecordInputUsage(It.IsAny<InputUsage>()), Times.Never);
    }

    [Test]
    public void LogRestrictedInputExactlyFourteenDaysBeforeHarvestThrowsBusinessRule()
    {
        var cycle = NewSownCycle();
        var input = new FarmInput(4, "Chemical Pesticide X", "Pesticide", true);
        var usage = new InputUsage(0, 1, 4, 2, 100, cycle.ExpectedHarvestDate.AddDays(-14));
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(cycle);
        _mockDao.Setup(x => x.GetInput(4)).Returns(input);

        Assert.Throws<RestrictedInputException>(() => _service.LogInputUsage(usage));
        _mockDao.Verify(x => x.RecordInputUsage(It.IsAny<InputUsage>()), Times.Never);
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
    public void LogUnrestrictedInputNearHarvestSucceeds()
    {
        var cycle = NewSownCycle();
        var input = new FarmInput(4, "Organic Spray", "Pesticide", false);
        var usage = new InputUsage(0, 1, 4, 2, 0, cycle.ExpectedHarvestDate);
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(cycle);
        _mockDao.Setup(x => x.GetInput(4)).Returns(input);
        _mockDao.Setup(x => x.RecordInputUsage(usage)).Returns(21);

        Assert.That(_service.LogInputUsage(usage), Is.EqualTo(21));
    }

    [TestCase(0, 10)]
    [TestCase(1, -1)]
    public void LogInputUsageRejectsInvalidQuantityOrCost(decimal quantity, decimal cost)
    {
        var usage = new InputUsage(0, 1, 4, quantity, cost, DateTime.Today);

        Assert.Throws<InputValidationException>(() => _service.LogInputUsage(usage));
        _mockDao.Verify(x => x.GetCropCycle(It.IsAny<int>()), Times.Never);
    }

    [Test]
    public void LogInputUsageRequiresSownCycle()
    {
        var usage = new InputUsage(0, 1, 4, 1, 0, DateTime.Today);
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(NewCropCycle());

        Assert.Throws<BusinessRuleException>(() => _service.LogInputUsage(usage));
    }

    [TestCase(-1)]
    [TestCase(31)]
    public void LogInputUsageRejectsDatesOutsideCycle(int dayOffset)
    {
        var cycle = NewSownCycle();
        var usage = new InputUsage(0, 1, 4, 1, 0,
            dayOffset < 0 ? cycle.StartDate.AddDays(dayOffset) : cycle.ExpectedHarvestDate.AddDays(dayOffset));
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(cycle);
        _mockDao.Setup(x => x.GetInput(4)).Returns(new FarmInput(4, "Compost", "Fertilizer", false));

        Assert.Throws<InputValidationException>(() => _service.LogInputUsage(usage));
    }

    [Test]
    public void ListProduceWithinHarvestQuantitySucceeds()
    {
        var cycle = new CropCycle(1, 1, 1, DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-10), DateTime.Today, 100, "Harvested");
        var lot = new ProduceLot(0, 1, 80, 0, 20, DateTime.Today);
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(cycle);
        _mockDao.Setup(x => x.GetTotalListedQuantity(1)).Returns(20);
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

        Assert.Throws<ProduceExceedsHarvestException>(() => _service.ListProduce(lot));
        _mockDao.Verify(x => x.CreateProduceLot(It.IsAny<ProduceLot>()), Times.Never);
    }

    [Test]
    public void RecordSaleAtOrAboveReservePriceSucceeds()
    {
        var sale = new Sale(0, 1, 1, 10, 25, 2, DateTime.Today);
        _mockDao.Setup(x => x.GetProduceLot(1)).Returns(new ProduceLot(1, 1, 10, 10, 20, DateTime.Today));
        _mockDao.Setup(x => x.RecordSale(sale)).Returns(40);

        Assert.That(_service.RecordSale(sale), Is.EqualTo(40));
    }

    [Test]
    public void RecordSaleAtReservePriceIsAllowed()
    {
        var sale = new Sale(0, 1, 1, 10, 20, 2, DateTime.Today);
        _mockDao.Setup(x => x.GetProduceLot(1)).Returns(new ProduceLot(1, 1, 10, 10, 20, DateTime.Today));
        _mockDao.Setup(x => x.RecordSale(sale)).Returns(40);

        Assert.That(_service.RecordSale(sale), Is.EqualTo(40));
    }

    [Test]
    public void RecordSaleBelowReservePriceThrowsSpecificException()
    {
        var sale = new Sale(0, 1, 1, 10, 15, 2, DateTime.Today);
        _mockDao.Setup(x => x.GetProduceLot(1)).Returns(new ProduceLot(1, 1, 10, 10, 20, DateTime.Today));

        Assert.Throws<SaleBelowReservePriceException>(() => _service.RecordSale(sale));
        _mockDao.Verify(x => x.RecordSale(It.IsAny<Sale>()), Times.Never);
    }

    [Test]
    public void RecordSaleAboveAvailableQuantityThrowsSpecificException()
    {
        var sale = new Sale(0, 1, 1, 20, 25, 2, DateTime.Today);
        _mockDao.Setup(x => x.GetProduceLot(1)).Returns(new ProduceLot(1, 1, 10, 10, 20, DateTime.Today));

        Assert.Throws<InsufficientProduceException>(() => _service.RecordSale(sale));
        _mockDao.Verify(x => x.RecordSale(It.IsAny<Sale>()), Times.Never);
    }

    [Test]
    public void RecordHarvestRejectsZeroQuantity()
    {
        Assert.Throws<InputValidationException>(() => _service.RecordHarvest(1, DateTime.Today, 0));
        _mockDao.Verify(x => x.GetCropCycle(It.IsAny<int>()), Times.Never);
    }

    [Test]
    public void RecordHarvestRequiresSownCycle()
    {
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(NewCropCycle());

        Assert.Throws<BusinessRuleException>(() => _service.RecordHarvest(1, DateTime.Today, 10));
    }

    [Test]
    public void RecordHarvestRejectsDateBeforeCycleStart()
    {
        var cycle = NewSownCycle();
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(cycle);

        Assert.Throws<InputValidationException>(() => _service.RecordHarvest(1, cycle.StartDate.AddDays(-1), 10));
    }

    [Test]
    public void ListProduceRejectsInvalidQuantityAndReservePrice()
    {
        var zeroQuantity = new ProduceLot(0, 1, 0, 0, 10, DateTime.Today);
        var negativeReserve = new ProduceLot(0, 1, 1, 0, -1, DateTime.Today);

        Assert.Multiple(() =>
        {
            Assert.Throws<InputValidationException>(() => _service.ListProduce(zeroQuantity));
            Assert.Throws<InputValidationException>(() => _service.ListProduce(negativeReserve));
        });
    }

    [Test]
    public void ListProduceRequiresHarvestedCycle()
    {
        _mockDao.Setup(x => x.GetCropCycle(1)).Returns(NewSownCycle());
        var lot = new ProduceLot(0, 1, 1, 0, 10, DateTime.Today);

        Assert.Throws<BusinessRuleException>(() => _service.ListProduce(lot));
    }

    [Test]
    public void RecordSaleRejectsNegativePriceAndCommission()
    {
        var negativePrice = new Sale(0, 1, 1, 1, -1, 0, DateTime.Today);
        var negativeCommission = new Sale(0, 1, 1, 1, 10, -1, DateTime.Today);

        Assert.Multiple(() =>
        {
            Assert.Throws<InputValidationException>(() => _service.RecordSale(negativePrice));
            Assert.Throws<InputValidationException>(() => _service.RecordSale(negativeCommission));
        });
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

    [TestCase(1, "Tomato", 100, 2500, 50, 2350, 2450)]
    [TestCase(2, "Maize", 100, 1500, 150, 1250, 1350)]
    public void GetCycleFinancialReportCalculatesNetRevenueAndProfit(
        int cycleId,
        string cropName,
        decimal inputCost,
        decimal grossRevenue,
        decimal commission,
        decimal expectedProfit,
        decimal expectedNetRevenue)
    {
        _mockDao.Setup(x => x.GetCycleFinancialReport()).Returns(new[]
        {
            new CropCycleFinancialSummary
            {
                CycleId = cycleId,
                CropName = cropName,
                TotalInputCost = inputCost,
                GrossRevenue = grossRevenue,
                TotalCommission = commission
            }
        });

        var result = _service.GetCycleFinancialReport();

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].CycleId, Is.EqualTo(cycleId));
        Assert.That(result[0].CropName, Is.EqualTo(cropName));
        Assert.That(result[0].NetRevenue, Is.EqualTo(expectedNetRevenue));
        Assert.That(result[0].Profit, Is.EqualTo(expectedProfit));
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
    public void RecordHarvestForMissingCycleThrowsRecordNotFoundFromService()
    {
        _mockDao.Setup(x => x.GetCropCycle(999))
            .Throws(new RecordNotFoundException("Crop cycle 999 was not found."));

        Assert.Throws<RecordNotFoundException>(() => _service.RecordHarvest(999, DateTime.Today, 10));
        _mockDao.Verify(x => x.RecordHarvest(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<decimal>()), Times.Never);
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

    [Test]
    public void ConsoleLocalizationUsesEnglishByDefault()
    {
        var localization = new ConsoleLocalization();

        Assert.That(localization.Language, Is.EqualTo(ConsoleLanguage.English));
        Assert.That(localization.Translate("1. Register farmer"), Is.EqualTo("1. Register farmer"));
    }

    [Test]
    public void ConsoleLocalizationToggleTranslatesFarmerMenuAndPrompt()
    {
        var localization = new ConsoleLocalization();

        localization.ToggleLanguage();

        Assert.That(localization.Language, Is.EqualTo(ConsoleLanguage.Tamil));
        Assert.That(localization.Translate("1. Register farmer"), Is.EqualTo("1. விவசாயியைப் பதிவு செய்யவும்"));
        Assert.That(localization.Translate("Farmer name: "), Is.EqualTo("விவசாயியின் பெயர்: "));
    }

    [Test]
    public void ConsoleLocalizationFormatsValuesAndTogglesBackToEnglish()
    {
        var localization = new ConsoleLocalization();
        localization.ToggleLanguage();

        Assert.That(localization.Format("Farmer registered with ID {0}.", 42), Is.EqualTo("விவசாயி பதிவு செய்யப்பட்டார். பதிவு எண்: 42."));

        localization.ToggleLanguage();

        Assert.That(localization.Language, Is.EqualTo(ConsoleLanguage.English));
        Assert.That(localization.Format("Farmer registered with ID {0}.", 42), Is.EqualTo("Farmer registered with ID 42."));
    }

    private static CropCycle NewCropCycle() => new(
        0, 1, 1, DateTime.Today, DateTime.Today.AddMonths(3), null, 0, "Planned");

    private static CropCycle NewSownCycle() => new(
        1, 1, 1, DateTime.Today.AddDays(-30), DateTime.Today.AddDays(30), null, 0, "Sown");
}
