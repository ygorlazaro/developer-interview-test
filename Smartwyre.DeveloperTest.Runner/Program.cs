using System;
using System.Collections.Generic;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner;

public class Program
{
    public static void Main(string[] args)
    {
        var rebateService = BuildDependencyInjection();

        Console.WriteLine("=== Smartwyre Rebate Calculator ===");

        Console.Write("Enter Rebate Identifier: ");
        var rebateIdentifier = Console.ReadLine();

        Console.Write("Enter Product Identifier: ");
        var productIdentifier = Console.ReadLine();

        Console.Write("Enter Volume: ");
        var volumeInput = Console.ReadLine();

        if (!int.TryParse(volumeInput, out var volume))
        {
            Console.WriteLine("Invalid volume entered.");
            return;
        }

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = rebateIdentifier,
            ProductIdentifier = productIdentifier,
            Volume = volume
        };


        var result = rebateService.Calculate(request);

        Console.WriteLine();

        if (result.Success)
        {
            Console.WriteLine("Rebate calculated successfully.");
        }
        else
        {
            Console.WriteLine("Failed to calculate rebate.");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    private static IRebateService BuildDependencyInjection()
    {
        IRebateDataStore rebateDataStore = new RebateDataStore();
        IProductDataStore productDataStore = new ProductDataStore();

        var calculators = new List<IIncentiveCalculator>
        {
            new FixedCashAmountCalculator(),
            new FixedRateRebateCalculator(),
            new AmountPerUomCalculator()
        };

        IRebateService rebateService = new RebateService(
            rebateDataStore,
            productDataStore,
            calculators
        );
        return rebateService;
    }
}
