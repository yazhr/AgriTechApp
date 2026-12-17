using AgriTechApp.Dao;
using AgriTechApp.Entity;
using AgriTechApp.Exception;
using AgriTechApp.Service;
using Microsoft.Data.SqlClient;
using System.Globalization;

namespace AgriTechApp.Main;

public static class MainModule
{
    public static int Run()
    {
        IAgriTechService service = new AgriTechService(new AgriTechDao());
        while (true)
        {
            ShowMenu();
            try
            {
                var choice = ReadInt("Choose an option: ");
                if (choice == 0)
                {
                    Console.WriteLine("Goodbye.");
                    return 0;
                }

                RunOption(choice, service);
            }
            catch (AgriTechException exception)
            {
                Console.WriteLine($"Unable to complete operation: {exception.Message}");
            }
            catch (SqlException exception)
            {
                Console.WriteLine($"Database operation failed: {exception.Message}");
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine($"Configuration error: {exception.Message}");
            }

            Console.WriteLine();
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("=== AgriTech Farm-to-Market ===");
        Console.WriteLine("1. Register farmer");
        Console.WriteLine("2. Register plot");
        Console.WriteLine("3. Register crop");
        Console.WriteLine("4. Register buyer");
        Console.WriteLine("5. Plan crop cycle");
        Console.WriteLine("6. Mark cycle as sown");
        Console.WriteLine("7. Log input usage");
        Console.WriteLine("8. Record harvest");
        Console.WriteLine("9. List produce lot");
        Console.WriteLine("10. Record sale");
        Console.WriteLine("11. R1 - Yield per acre");
        Console.WriteLine("12. R2 - Cost versus revenue per cycle");
        Console.WriteLine("13. R3 - Most profitable crops");
        Console.WriteLine("14. View records and IDs");
        Console.WriteLine("15. Register farm input");
        Console.WriteLine("16. Market price insights");
        Console.WriteLine("0. Exit");
    }

    private static void RunOption(int choice, IAgriTechService service)
    {
        switch (choice)
        {
            case 1:
                Console.WriteLine($"Farmer registered with ID {service.RegisterFarmer(new Farmer(0, ReadRequired("Farmer name: "), ReadRequired("Phone: "), ReadRequired("Address: ")))}.");
                break;
            case 2:
                Console.WriteLine($"Plot registered with ID {service.RegisterPlot(new Plot(0, ReadInt("Farmer ID: "), ReadRequired("Plot name: "), ReadDecimal("Area in acres: "), ReadRequired("Location: ")))}.");
                break;
            case 3:
                Console.WriteLine($"Crop registered with ID {service.RegisterCrop(new Crop(0, ReadRequired("Crop name: "), ReadRequired("Crop type: ")))}.");
                break;
            case 4:
                Console.WriteLine($"Buyer registered with ID {service.RegisterBuyer(new Buyer(0, ReadRequired("Buyer name: "), ReadRequired("Phone: "), ReadRequired("Address: ")))}.");
                break;
            case 5:
                var cycle = new CropCycle(0, ReadInt("Plot ID: "), ReadInt("Crop ID: "), ReadDate("Cycle start date (yyyy-MM-dd): "), ReadDate("Expected harvest date (yyyy-MM-dd): "), null, 0, "Planned");
                Console.WriteLine($"Crop cycle planned with ID {service.PlanCropCycle(cycle)}.");
                break;
            case 6:
                service.MarkCycleSown(ReadInt("Cycle ID: "));
                Console.WriteLine("Crop cycle marked as sown.");
                break;
            case 7:
                var usage = new InputUsage(0, ReadInt("Cycle ID: "), ReadInt("Input ID: "), ReadDecimal("Quantity used: "), ReadDecimal("Cost: "), ReadDate("Usage date (yyyy-MM-dd): "));
                Console.WriteLine($"Input usage recorded with ID {service.LogInputUsage(usage)}.");
                break;
            case 8:
                service.RecordHarvest(ReadInt("Cycle ID: "), ReadDate("Harvest date (yyyy-MM-dd): "), ReadDecimal("Harvested quantity: "));
                Console.WriteLine("Harvest recorded.");
                break;
            case 9:
                var lot = new ProduceLot(0, ReadInt("Cycle ID: "), ReadDecimal("Quantity to list: "), 0, ReadDecimal("Reserve price per unit: "), DateTime.Today);
                Console.WriteLine($"Produce lot listed with ID {service.ListProduce(lot)}.");
                break;
            case 10:
                var sale = new Sale(0, ReadInt("Lot ID: "), ReadInt("Buyer ID: "), ReadDecimal("Quantity sold: "), ReadDecimal("Sale price per unit: "), ReadDecimal("Commission rate (%): "), ReadDate("Sale date (yyyy-MM-dd): "));
                Console.WriteLine($"Sale recorded with ID {service.RecordSale(sale)}.");
                break;
            case 11:
                foreach (var row in service.GetYieldPerAcreReport())
                    Console.WriteLine($"{row.CropName}: yield {row.TotalYield}, yield/acre {row.YieldPerAcre}");
                break;
            case 12:
                foreach (var row in service.GetCycleFinancialReport())
                    Console.WriteLine($"Cycle {row.CycleId} ({row.CropName}): cost {row.TotalInputCost:C}, revenue {row.GrossRevenue:C}, commission {row.TotalCommission:C}, profit {row.Profit:C}");
                break;
            case 13:
                foreach (var row in service.GetMostProfitableCropsReport())
                    Console.WriteLine($"{row.CropName}: profit {row.TotalProfit:C} (cost {row.TotalCost:C}, revenue {row.TotalRevenue:C}, commission {row.TotalCommission:C})");
                break;
            case 14:
                ShowRecords(service);
                break;
            case 15:
                var input = new FarmInput(0, ReadRequired("Input name: "), ReadRequired("Input type: "), ReadYesNo("Is this input restricted? (y/n): "));
                Console.WriteLine($"Input registered with ID {service.RegisterInput(input)}.");
                break;
            case 16:
                var marketInsights = service.GetMarketPriceInsightsReport();
                if (marketInsights.Count == 0)
                {
                    Console.WriteLine("No sales are available for market price analysis.");
                    break;
                }
                foreach (var row in marketInsights)
                {
                    Console.WriteLine($"{row.CropName}: average sale price {row.AverageSalePrice:C}, highest sale price {row.HighestSalePrice:C} (buyer: {row.HighestPriceBuyerName}), quantity sold {row.TotalQuantitySold}");
                }
                break;
            default:
                Console.WriteLine("Choose one of the listed menu options.");
                break;
        }
    }

    private static void ShowRecords(IAgriTechService service)
    {
        Console.WriteLine("--- View records and IDs ---");
        Console.WriteLine("1. Farmers");
        Console.WriteLine("2. Plots");
        Console.WriteLine("3. Crops");
        Console.WriteLine("4. Inputs (including restricted status)");
        Console.WriteLine("5. Buyers");
        Console.WriteLine("6. Crop cycles");
        Console.WriteLine("7. Produce lots");
        Console.WriteLine("8. Input usage history");
        Console.WriteLine("9. Sales history");
        Console.WriteLine("0. Return to main menu");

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
            Console.WriteLine("No records found.");
            return;
        }

        foreach (var record in records)
        {
            Console.WriteLine($"ID {record.Id}: {record.Name} | {record.Details}");
        }
    }

    private static string ReadRequired(string prompt)
    {
        Console.Write(prompt);
        var value = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(value))
            throw new InputValidationException("Input cannot be empty.");
        return value.Trim();
    }

    private static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        var value = Console.ReadLine();
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
            throw new InputValidationException("Enter a valid whole number.");
        return result;
    }

    private static decimal ReadDecimal(string prompt)
    {
        Console.Write(prompt);
        var value = Console.ReadLine();
        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var result))
            throw new InputValidationException("Enter a valid decimal number using '.' as the decimal separator.");
        return result;
    }

    private static bool ReadYesNo(string prompt)
    {
        Console.Write(prompt);
        var value = Console.ReadLine()?.Trim().ToLowerInvariant();
        return value switch
        {
            "y" or "yes" => true,
            "n" or "no" => false,
            _ => throw new InputValidationException("Enter y/yes or n/no.")
        };
    }

    private static DateTime ReadDate(string prompt)
    {
        Console.Write(prompt);
        var value = Console.ReadLine();
        if (!DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
            throw new InputValidationException("Enter a valid date in yyyy-MM-dd format.");
        return result;
    }
}
