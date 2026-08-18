using System;
using System.Collections.Generic;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main(string[] args)
    {
        var request = args.Length >= 3
            ? CreateRequest(args[0], args[1], args[2])
            : PromptForRequest();

        var rebateRepository = new DemoRebateRepository();
        var productRepository = new DemoProductRepository();
        var rebateService = new RebateService(
            rebateRepository,
            productRepository,
            new IIncentiveRebateCalculator[]
            {
                new FixedCashAmountCalculator(),
                new FixedRateRebateCalculator(),
                new AmountPerUomCalculator(),
            });

        var result = rebateService.Calculate(request);

        Console.WriteLine(result.Success
            ? $"Rebate calculated successfully. Stored amount: {rebateRepository.LastStoredAmount:0.##}"
            : "Rebate calculation failed.");
    }

    private static CalculateRebateRequest PromptForRequest()
    {
        Console.WriteLine("Available rebate identifiers: rebate-fixed-cash, rebate-fixed-rate, rebate-amount-per-uom");
        Console.WriteLine("Available product identifiers: product-cash, product-rate, product-uom");

        Console.Write("Rebate identifier: ");
        var rebateIdentifier = Console.ReadLine();

        Console.Write("Product identifier: ");
        var productIdentifier = Console.ReadLine();

        Console.Write("Volume: ");
        var volume = Console.ReadLine();

        return CreateRequest(rebateIdentifier, productIdentifier, volume);
    }

    private static CalculateRebateRequest CreateRequest(string rebateIdentifier, string productIdentifier, string volume)
    {
        if (!decimal.TryParse(volume, out var parsedVolume))
        {
            throw new ArgumentException("Volume must be a valid decimal value.", nameof(volume));
        }

        return new CalculateRebateRequest
        {
            RebateIdentifier = rebateIdentifier,
            ProductIdentifier = productIdentifier,
            Volume = parsedVolume,
        };
    }

    private sealed class DemoProductRepository : IProductRepository
    {
        private readonly Dictionary<string, Product> products = new(StringComparer.OrdinalIgnoreCase)
        {
            ["product-cash"] = new Product
            {
                Identifier = "product-cash",
                SupportedIncentives = SupportedIncentiveType.FixedCashAmount,
            },
            ["product-rate"] = new Product
            {
                Identifier = "product-rate",
                Price = 25m,
                SupportedIncentives = SupportedIncentiveType.FixedRateRebate,
            },
            ["product-uom"] = new Product
            {
                Identifier = "product-uom",
                SupportedIncentives = SupportedIncentiveType.AmountPerUom,
            },
        };

        public Product GetProduct(string productIdentifier)
        {
            products.TryGetValue(productIdentifier ?? string.Empty, out var product);
            return product;
        }
    }

    private sealed class DemoRebateRepository : IRebateRepository
    {
        private readonly Dictionary<string, Rebate> rebates = new(StringComparer.OrdinalIgnoreCase)
        {
            ["rebate-fixed-cash"] = new Rebate
            {
                Identifier = "rebate-fixed-cash",
                Incentive = IncentiveType.FixedCashAmount,
                Amount = 100m,
            },
            ["rebate-fixed-rate"] = new Rebate
            {
                Identifier = "rebate-fixed-rate",
                Incentive = IncentiveType.FixedRateRebate,
                Percentage = 0.15m,
            },
            ["rebate-amount-per-uom"] = new Rebate
            {
                Identifier = "rebate-amount-per-uom",
                Incentive = IncentiveType.AmountPerUom,
                Amount = 5m,
            },
        };

        public decimal LastStoredAmount { get; private set; }

        public Rebate GetRebate(string rebateIdentifier)
        {
            rebates.TryGetValue(rebateIdentifier ?? string.Empty, out var rebate);
            return rebate;
        }

        public void StoreCalculationResult(Rebate rebate, decimal rebateAmount)
        {
            LastStoredAmount = rebateAmount;
        }
    }
}
