using AgriTechApp.Entity;
using AgriTechApp.Main;
using AgriTechApp.Service;
using Moq;

namespace AgriTechApp.Tests;

[NonParallelizable]
public sealed class MainModuleTests
{
    [Test]
    public void RunDispatchesAllMenuActionsAndReturnsOnExit()
    {
        var service = new Mock<IAgriTechService>();
        service.Setup(x => x.GetYieldPerAcreReport()).Returns(Array.Empty<YieldPerAcreReport>());
        service.Setup(x => x.GetCycleFinancialReport()).Returns(Array.Empty<CropCycleFinancialSummary>());
        service.Setup(x => x.GetMostProfitableCropsReport()).Returns(Array.Empty<CropProfitReport>());
        service.Setup(x => x.GetMarketPriceInsightsReport()).Returns(Array.Empty<MarketPriceInsightReport>());
        var input = string.Join(Environment.NewLine,
            "1", "Amal", "555-0101", "Farm address",
            "2", "1", "North field", "2.5", "Pollachi",
            "3", "Tomato", "Vegetable",
            "4", "Fresh Mart", "555-0102", "Town",
            "5", "1", "1", "2026-01-01", "2026-03-01",
            "6", "1",
            "7", "1", "1", "2", "10", "2026-02-01",
            "8", "1", "2026-03-01", "100",
            "9", "1", "50", "20",
            "10", "1", "1", "5", "25", "2", "2026-03-02",
            "11", "12", "13", "14", "0",
            "15", "Compost", "Fertilizer", "y",
            "16", "17", "17", "0");

        var (exitCode, output) = RunWithInput(input, service.Object);

        Assert.Multiple(() =>
        {
            Assert.That(exitCode, Is.Zero);
            Assert.That(output, Does.Contain("Farmer registered with ID"));
            Assert.That(output, Does.Contain("Plot registered with ID"));
            Assert.That(output, Does.Contain("Crop cycle planned with ID"));
            Assert.That(output, Does.Contain("No sales are available for market price analysis."));
            Assert.That(output, Does.Contain("மொழி தமிழாக மாற்றப்பட்டது."));
            Assert.That(output, Does.Contain("Language changed to English."));
            Assert.That(output, Does.Contain("Goodbye."));
        });

        service.Verify(x => x.RegisterFarmer(It.IsAny<Farmer>()), Times.Once);
        service.Verify(x => x.RegisterPlot(It.IsAny<Plot>()), Times.Once);
        service.Verify(x => x.RegisterCrop(It.IsAny<Crop>()), Times.Once);
        service.Verify(x => x.RegisterBuyer(It.IsAny<Buyer>()), Times.Once);
        service.Verify(x => x.PlanCropCycle(It.IsAny<CropCycle>()), Times.Once);
        service.Verify(x => x.MarkCycleSown(1), Times.Once);
        service.Verify(x => x.LogInputUsage(It.IsAny<InputUsage>()), Times.Once);
        service.Verify(x => x.RecordHarvest(1, new DateTime(2026, 3, 1), 100), Times.Once);
        service.Verify(x => x.ListProduce(It.IsAny<ProduceLot>()), Times.Once);
        service.Verify(x => x.RecordSale(It.IsAny<Sale>()), Times.Once);
        service.Verify(x => x.RegisterInput(It.IsAny<FarmInput>()), Times.Once);
    }

    [Test]
    public void RunBrowsesEveryRecordTypeAndDisplaysRows()
    {
        var service = new Mock<IAgriTechService>();
        var record = new[] { new LookupRecord { Id = 3, Name = "Tomato", Details = "Vegetable" } };
        service.Setup(x => x.GetFarmers()).Returns(record);
        service.Setup(x => x.GetPlots()).Returns(record);
        service.Setup(x => x.GetCrops()).Returns(record);
        service.Setup(x => x.GetInputs()).Returns(record);
        service.Setup(x => x.GetBuyers()).Returns(record);
        service.Setup(x => x.GetCropCycles()).Returns(record);
        service.Setup(x => x.GetProduceLots()).Returns(record);
        service.Setup(x => x.GetInputUsages()).Returns(record);
        service.Setup(x => x.GetSales()).Returns(record);
        var input = string.Join(Environment.NewLine,
            "14", "1", "14", "2", "14", "3", "14", "4", "14", "5", "14", "6",
            "14", "7", "14", "8", "14", "9", "14", "0", "0");

        var (exitCode, output) = RunWithInput(input, service.Object);

        Assert.That(exitCode, Is.Zero);
        Assert.That(output, Does.Contain("ID 3: Tomato | Vegetable"));
        service.Verify(x => x.GetFarmers(), Times.Once);
        service.Verify(x => x.GetPlots(), Times.Once);
        service.Verify(x => x.GetCrops(), Times.Once);
        service.Verify(x => x.GetInputs(), Times.Once);
        service.Verify(x => x.GetBuyers(), Times.Once);
        service.Verify(x => x.GetCropCycles(), Times.Once);
        service.Verify(x => x.GetProduceLots(), Times.Once);
        service.Verify(x => x.GetInputUsages(), Times.Once);
        service.Verify(x => x.GetSales(), Times.Once);
    }

    [Test]
    public void RunDisplaysPopulatedReportsAndNonEmptyMarketInsights()
    {
        var service = new Mock<IAgriTechService>();
        service.Setup(x => x.GetYieldPerAcreReport()).Returns(new[]
        {
            new YieldPerAcreReport { CropName = "Tomato", TotalYield = 100, YieldPerAcre = 50 }
        });
        service.Setup(x => x.GetCycleFinancialReport()).Returns(new[]
        {
            new CropCycleFinancialSummary
            {
                CycleId = 2, CropName = "Tomato", TotalInputCost = 100,
                GrossRevenue = 500, TotalCommission = 10, Profit = 390
            }
        });
        service.Setup(x => x.GetMostProfitableCropsReport()).Returns(new[]
        {
            new CropProfitReport { CropName = "Tomato", TotalProfit = 390, TotalCost = 100, TotalRevenue = 500, TotalCommission = 10 }
        });
        service.Setup(x => x.GetMarketPriceInsightsReport()).Returns(new[]
        {
            new MarketPriceInsightReport
            {
                CropName = "Tomato", AverageSalePrice = 25,
                HighestSalePrice = 30, HighestPriceBuyerName = "Fresh Mart", TotalQuantitySold = 20
            }
        });

        var (exitCode, output) = RunWithInput("11\n12\n13\n16\n0", service.Object);

        Assert.Multiple(() =>
        {
            Assert.That(exitCode, Is.Zero);
            Assert.That(output, Does.Contain("Tomato: yield 100, yield/acre 50"));
            Assert.That(output, Does.Contain("Cycle 2 (Tomato)"));
            Assert.That(output, Does.Contain("Cycle 2 (Tomato): cost"));
            Assert.That(output, Does.Contain("revenue"));
            Assert.That(output, Does.Contain("Tomato: profit"));
            Assert.That(output, Does.Contain("Fresh Mart"));
        });
    }

    [Test]
    public void RunDisplaysEmptyMessageForMostProfitableCrops()
    {
        var service = new Mock<IAgriTechService>();
        service.Setup(x => x.GetMostProfitableCropsReport()).Returns(Array.Empty<CropProfitReport>());

        var (exitCode, output) = RunWithInput("13\n0", service.Object);

        Assert.Multiple(() =>
        {
            Assert.That(exitCode, Is.Zero);
            Assert.That(output, Does.Contain("No crop profitability data is available."));
        });
        service.Verify(x => x.GetMostProfitableCropsReport(), Times.Once);
    }

    [Test]
    public void RunHandlesInvalidMenuAndPromptValuesWithoutTerminating()
    {
        var service = new Mock<IAgriTechService>();
        var input = string.Join(Environment.NewLine,
            "not-a-number", "99", "1", "", "2", "not-an-id",
            "2", "1", "North field", "not-a-decimal",
            "3", "", "15", "Compost", "Fertilizer", "maybe",
            "5", "1", "1", "not-a-date", "14", "99", "0");

        var (exitCode, output) = RunWithInput(input, service.Object);

        Assert.Multiple(() =>
        {
            Assert.That(exitCode, Is.Zero);
            Assert.That(output, Does.Contain("Enter a valid whole number."));
            Assert.That(output, Does.Contain("Choose one of the listed menu options."));
            Assert.That(output, Does.Contain("Input cannot be empty."));
            Assert.That(output, Does.Contain("Enter a valid decimal number using '.' as the decimal separator."));
            Assert.That(output, Does.Contain("Enter y/yes or n/no."));
            Assert.That(output, Does.Contain("Enter a valid date in yyyy-MM-dd format."));
            Assert.That(output, Does.Contain("Choose a listed record type."));
        });
    }

    [TestCase("y", true)]
    [TestCase("yes", true)]
    [TestCase("ஆம்", true)]
    [TestCase("n", false)]
    [TestCase("no", false)]
    [TestCase("இல்லை", false)]
    public void RunAcceptsEnglishAndTamilYesNoValues(string inputValue, bool expected)
    {
        var service = new Mock<IAgriTechService>();
        service.Setup(x => x.RegisterInput(It.IsAny<FarmInput>())).Returns(1);
        var input = $"15{Environment.NewLine}Test input{Environment.NewLine}Fertilizer{Environment.NewLine}{inputValue}{Environment.NewLine}0";

        var (exitCode, output) = RunWithInput(input, service.Object);

        Assert.Multiple(() =>
        {
            Assert.That(exitCode, Is.Zero);
            Assert.That(output, Does.Contain("Input registered with ID 1."));
        });
        service.Verify(x => x.RegisterInput(It.Is<FarmInput>(value => value.IsRestricted == expected)), Times.Once);
    }

    [Test]
    public void RunUsesDefaultServiceAndExitsAtEndOfInput()
    {
        var (exitCode, output) = RunWithInput(string.Empty, null);

        Assert.Multiple(() =>
        {
            Assert.That(exitCode, Is.Zero);
            Assert.That(output, Does.Contain("AgriTech Farm-to-Market"));
            Assert.That(output, Does.Contain("Goodbye."));
        });
    }

    [Test]
    public void RunSurfacesConfigurationErrorsFromService()
    {
        var service = new Mock<IAgriTechService>();
        service.Setup(x => x.GetMarketPriceInsightsReport()).Throws(new InvalidOperationException("Test configuration error."));

        var (exitCode, output) = RunWithInput("16\n0", service.Object);

        Assert.Multiple(() =>
        {
            Assert.That(exitCode, Is.Zero);
            Assert.That(output, Does.Contain("Configuration error: Test configuration error."));
        });
    }

    [Test]
    public void RunTranslatesBusinessExceptionsAndShowsEmptyRecords()
    {
        var service = new Mock<IAgriTechService>();
        service.Setup(x => x.GetFarmers()).Returns(Array.Empty<LookupRecord>());
        service.Setup(x => x.RegisterFarmer(It.IsAny<Farmer>())).Throws(new AgriTechApp.Exception.InputValidationException("Farmer details are invalid."));
        var input = string.Join(Environment.NewLine,
            "14", "1", "1", "Arun", "555-0101", "Farm", "0");

        var (exitCode, output) = RunWithInput(input, service.Object);

        Assert.Multiple(() =>
        {
            Assert.That(exitCode, Is.Zero);
            Assert.That(output, Does.Contain("No records found."));
            Assert.That(output, Does.Contain("Unable to complete operation: Farmer details are invalid."));
        });
    }

    private static (int ExitCode, string Output) RunWithInput(string input, IAgriTechService? service)
    {
        var originalInput = Console.In;
        var originalOutput = Console.Out;
        using var reader = new StringReader(input);
        using var writer = new StringWriter();
        try
        {
            Console.SetIn(reader);
            Console.SetOut(writer);
            var exitCode = MainModule.Run(service);
            return (exitCode, writer.ToString());
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }
    }
}
