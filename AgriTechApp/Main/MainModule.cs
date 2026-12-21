using AgriTechApp.Dao;
using AgriTechApp.Entity;
using AgriTechApp.Exception;
using AgriTechApp.Service;
using Microsoft.Data.SqlClient;
using System.Globalization;

namespace AgriTechApp.Main;

public static class MainModule
{
    private static readonly ConsoleLocalization Localization = new();

    private static string T(string text) => Localization.Translate(text);

    public static int Run(IAgriTechService? testService = null)
    {
        if (Localization.Language == ConsoleLanguage.Tamil)
        {
            Localization.ToggleLanguage();
        }

        IAgriTechService service = testService ?? new AgriTechService(new AgriTechDao());
        while (true)
        {
            ShowMenu();
            try
            {
                var choice = ReadInt("Choose an option: ");
                if (choice == 0)
                {
                    Console.WriteLine(T("Goodbye."));
                    return 0;
                }

                if (choice == 17)
                {
                    var language = Localization.ToggleLanguage();
                    Console.WriteLine(T(language == ConsoleLanguage.Tamil ? "Language changed to Tamil." : "Language changed to English."));
                    continue;
                }

                RunOption(choice, service);
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine(T("Goodbye."));
                return 0;
            }
            catch (AgriTechException exception)
            {
                Console.WriteLine(Localization.Format("Unable to complete operation: {0}", T(exception.Message)));
            }
            catch (SqlException exception)
            {
                Console.WriteLine(Localization.Format("Database operation failed: {0}", exception.Message));
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine(Localization.Format("Configuration error: {0}", exception.Message));
            }

            Console.WriteLine();
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine(T("=== AgriTech Farm-to-Market ==="));
        Console.WriteLine(T("1. Register farmer"));
        Console.WriteLine(T("2. Register plot"));
        Console.WriteLine(T("3. Register crop"));
        Console.WriteLine(T("4. Register buyer"));
        Console.WriteLine(T("5. Plan crop cycle"));
        Console.WriteLine(T("6. Mark cycle as sown"));
        Console.WriteLine(T("7. Log input usage"));
        Console.WriteLine(T("8. Record harvest"));
        Console.WriteLine(T("9. List produce lot"));
        Console.WriteLine(T("10. Record sale"));
        Console.WriteLine(T("11. R1 - Yield per acre"));
        Console.WriteLine(T("12. R2 - Cost versus revenue per cycle"));
        Console.WriteLine(T("13. R3 - Most profitable crops"));
        Console.WriteLine(T("14. View records and IDs"));
        Console.WriteLine(T("15. Register farm input"));
        Console.WriteLine(T("16. Market price insights"));
        Console.WriteLine(T("17. Switch language (English/Tamil)"));
        Console.WriteLine(T("0. Exit"));
    }

    private static void RunOption(int choice, IAgriTechService service)
    {
        switch (choice)
        {
            case 1:
                Console.WriteLine(Localization.Format("Farmer registered with ID {0}.", service.RegisterFarmer(new Farmer(0, ReadRequired("Farmer name: "), ReadRequired("Phone: "), ReadRequired("Address: ")))));
                break;
            case 2:
                Console.WriteLine(Localization.Format("Plot registered with ID {0}.", service.RegisterPlot(new Plot(0, ReadInt("Farmer ID: "), ReadRequired("Plot name: "), ReadDecimal("Area in acres: "), ReadRequired("Location: ")))));
                break;
            case 3:
                Console.WriteLine(Localization.Format("Crop registered with ID {0}.", service.RegisterCrop(new Crop(0, ReadRequired("Crop name: "), ReadRequired("Crop type: ")))));
                break;
            case 4:
                Console.WriteLine(Localization.Format("Buyer registered with ID {0}.", service.RegisterBuyer(new Buyer(0, ReadRequired("Buyer name: "), ReadRequired("Phone: "), ReadRequired("Address: ")))));
                break;
            case 5:
                var cycle = new CropCycle(0, ReadInt("Plot ID: "), ReadInt("Crop ID: "), ReadDate("Cycle start date (yyyy-MM-dd): "), ReadDate("Expected harvest date (yyyy-MM-dd): "), null, 0, "Planned");
                Console.WriteLine(Localization.Format("Crop cycle planned with ID {0}.", service.PlanCropCycle(cycle)));
                break;
            case 6:
                service.MarkCycleSown(ReadInt("Cycle ID: "));
                Console.WriteLine(T("Crop cycle marked as sown."));
                break;
            case 7:
                var usage = new InputUsage(0, ReadInt("Cycle ID: "), ReadInt("Input ID: "), ReadDecimal("Quantity used: "), ReadDecimal("Cost: "), ReadDate("Usage date (yyyy-MM-dd): "));
                Console.WriteLine(Localization.Format("Input usage recorded with ID {0}.", service.LogInputUsage(usage)));
                break;
            case 8:
                service.RecordHarvest(ReadInt("Cycle ID: "), ReadDate("Harvest date (yyyy-MM-dd): "), ReadDecimal("Harvested quantity: "));
                Console.WriteLine(T("Harvest recorded."));
                break;
            case 9:
                var lot = new ProduceLot(0, ReadInt("Cycle ID: "), ReadDecimal("Quantity to list: "), 0, ReadDecimal("Reserve price per unit: "), DateTime.Today);
                Console.WriteLine(Localization.Format("Produce lot listed with ID {0}.", service.ListProduce(lot)));
                break;
            case 10:
                var sale = new Sale(0, ReadInt("Lot ID: "), ReadInt("Buyer ID: "), ReadDecimal("Quantity sold: "), ReadDecimal("Sale price per unit: "), ReadDecimal("Commission rate (%): "), ReadDate("Sale date (yyyy-MM-dd): "));
                Console.WriteLine(Localization.Format("Sale recorded with ID {0}.", service.RecordSale(sale)));
                break;
            case 11:
                foreach (var row in service.GetYieldPerAcreReport())
                    Console.WriteLine(Localization.Format("{0}: yield {1}, yield/acre {2}", row.CropName, row.TotalYield, row.YieldPerAcre));
                break;
            case 12:
                foreach (var row in service.GetCycleFinancialReport())
                    Console.WriteLine(Localization.Format("Cycle {0} ({1}): cost {2:C}, revenue {3:C}", row.CycleId, row.CropName, row.TotalInputCost, row.GrossRevenue));
                break;
            case 13:
                var profitableCrops = service.GetMostProfitableCropsReport();
                if (profitableCrops.Count == 0)
                {
                    Console.WriteLine(T("No crop profitability data is available."));
                    break;
                }
                foreach (var row in profitableCrops)
                    Console.WriteLine(Localization.Format("{0}: profit {1:C} (cost {2:C}, revenue {3:C}, commission {4:C})", row.CropName, row.TotalProfit, row.TotalCost, row.TotalRevenue, row.TotalCommission));
                break;
            case 14:
                ShowRecords(service);
                break;
            case 15:
                var input = new FarmInput(0, ReadRequired("Input name: "), ReadRequired("Input type: "), ReadYesNo("Is this input restricted? (y/n): "));
                Console.WriteLine(Localization.Format("Input registered with ID {0}.", service.RegisterInput(input)));
                break;
            case 16:
                var marketInsights = service.GetMarketPriceInsightsReport();
                if (marketInsights.Count == 0)
                {
                    Console.WriteLine(T("No sales are available for market price analysis."));
                    break;
                }
                foreach (var row in marketInsights)
                {
                    Console.WriteLine(Localization.Format("{0}: average sale price {1:C}, highest sale price {2:C} (buyer: {3}), quantity sold {4}", row.CropName, row.AverageSalePrice, row.HighestSalePrice, row.HighestPriceBuyerName, row.TotalQuantitySold));
                }
                break;
            default:
                Console.WriteLine(T("Choose one of the listed menu options."));
                break;
        }
    }

    private static void ShowRecords(IAgriTechService service)
    {
        Console.WriteLine(T("--- View records and IDs ---"));
        Console.WriteLine(T("1. Farmers"));
        Console.WriteLine(T("2. Plots"));
        Console.WriteLine(T("3. Crops"));
        Console.WriteLine(T("4. Inputs (including restricted status)"));
        Console.WriteLine(T("5. Buyers"));
        Console.WriteLine(T("6. Crop cycles"));
        Console.WriteLine(T("7. Produce lots"));
        Console.WriteLine(T("8. Input usage history"));
        Console.WriteLine(T("9. Sales history"));
        Console.WriteLine(T("0. Return to main menu"));

        var selection = ReadInt("Choose records to view: ");
        var records = selection switch
        {
            1 => service.GetFarmers(),
            2 => service.GetPlots(),
            3 => service.GetCrops(),
            4 => service.GetInputs(),
            5 => service.GetBuyers(),
            6 => service.GetCropCycles(),
            7 => service.GetProduceLots(),
            8 => service.GetInputUsages(),
            9 => service.GetSales(),
            0 => Array.Empty<LookupRecord>(),
            _ => throw new InputValidationException("Choose a listed record type.")
        };

        if (selection == 0)
        {
            return;
        }
        if (records.Count == 0)
        {
            Console.WriteLine(T("No records found."));
            return;
        }

        foreach (var record in records)
        {
            Console.WriteLine(Localization.Format("ID {0}: {1} | {2}", record.Id, record.Name, record.Details));
        }
    }

    private static string ReadRequired(string prompt)
    {
        Console.Write(T(prompt));
        var value = Console.ReadLine();
        if (value is null)
            throw new EndOfStreamException();
        if (string.IsNullOrWhiteSpace(value))
            throw new InputValidationException(T("Input cannot be empty."));
        return value.Trim();
    }

    private static int ReadInt(string prompt)
    {
        Console.Write(T(prompt));
        var value = Console.ReadLine();
        if (value is null)
            throw new EndOfStreamException();
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
            throw new InputValidationException(T("Enter a valid whole number."));
        return result;
    }

    private static decimal ReadDecimal(string prompt)
    {
        Console.Write(T(prompt));
        var value = Console.ReadLine();
        if (value is null)
            throw new EndOfStreamException();
        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var result))
            throw new InputValidationException(T("Enter a valid decimal number using '.' as the decimal separator."));
        return result;
    }

    private static bool ReadYesNo(string prompt)
    {
        Console.Write(T(prompt));
        var line = Console.ReadLine();
        if (line is null)
            throw new EndOfStreamException();
        var value = line.Trim().ToLowerInvariant();
        return value switch
        {
            "y" or "yes" or "ஆம்" => true,
            "n" or "no" or "இல்லை" => false,
            _ => throw new InputValidationException(T("Enter y/yes or n/no."))
        };
    }

    private static DateTime ReadDate(string prompt)
    {
        Console.Write(T(prompt));
        var value = Console.ReadLine();
        if (value is null)
            throw new EndOfStreamException();
        if (!DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
            throw new InputValidationException(T("Enter a valid date in yyyy-MM-dd format."));
        return result;
    }
}
