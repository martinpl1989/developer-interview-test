using System.Collections.Generic;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests;

public class PaymentServiceTests
{
    [Fact]
    public void Calculate_ReturnsFalse_WhenRebateIsMissing()
    {
        var rebateRepository = new TestRebateRepository();
        var productRepository = new TestProductRepository();
        var service = CreateService(rebateRepository, productRepository);

        var result = service.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "missing",
            ProductIdentifier = "product",
            Volume = 10m,
        });

        Assert.False(result.Success);
        Assert.False(rebateRepository.StoreCalculationResultCalled);
    }

    [Fact]
    public void Calculate_StoresFixedCashAmount_WhenRequestIsValid()
    {
        var rebateRepository = new TestRebateRepository
        {
            Rebate = new Rebate
            {
                Identifier = "rebate",
                Incentive = IncentiveType.FixedCashAmount,
                Amount = 250m,
            },
        };
        var productRepository = new TestProductRepository
        {
            Product = new Product
            {
                Identifier = "product",
                SupportedIncentives = SupportedIncentiveType.FixedCashAmount,
            },
        };
        var service = CreateService(rebateRepository, productRepository);

        var result = service.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "rebate",
            ProductIdentifier = "product",
            Volume = 1m,
        });

        Assert.True(result.Success);
        Assert.True(rebateRepository.StoreCalculationResultCalled);
        Assert.Equal(250m, rebateRepository.StoredAmount);
    }

    [Fact]
    public void Calculate_StoresFixedRateAmount_WhenRequestIsValid()
    {
        var rebateRepository = new TestRebateRepository
        {
            Rebate = new Rebate
            {
                Identifier = "rebate",
                Incentive = IncentiveType.FixedRateRebate,
                Percentage = 0.1m,
            },
        };
        var productRepository = new TestProductRepository
        {
            Product = new Product
            {
                Identifier = "product",
                Price = 200m,
                SupportedIncentives = SupportedIncentiveType.FixedRateRebate,
            },
        };
        var service = CreateService(rebateRepository, productRepository);

        var result = service.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "rebate",
            ProductIdentifier = "product",
            Volume = 5m,
        });

        Assert.True(result.Success);
        Assert.Equal(100m, rebateRepository.StoredAmount);
    }

    [Fact]
    public void Calculate_ReturnsFalse_WhenProductDoesNotSupportIncentive()
    {
        var rebateRepository = new TestRebateRepository
        {
            Rebate = new Rebate
            {
                Identifier = "rebate",
                Incentive = IncentiveType.AmountPerUom,
                Amount = 12m,
            },
        };
        var productRepository = new TestProductRepository
        {
            Product = new Product
            {
                Identifier = "product",
                SupportedIncentives = SupportedIncentiveType.FixedCashAmount,
            },
        };
        var service = CreateService(rebateRepository, productRepository);

        var result = service.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "rebate",
            ProductIdentifier = "product",
            Volume = 3m,
        });

        Assert.False(result.Success);
        Assert.False(rebateRepository.StoreCalculationResultCalled);
    }

    [Fact]
    public void Calculate_StoresAmountPerUom_WhenRequestIsValid()
    {
        var rebateRepository = new TestRebateRepository
        {
            Rebate = new Rebate
            {
                Identifier = "rebate",
                Incentive = IncentiveType.AmountPerUom,
                Amount = 4m,
            },
        };
        var productRepository = new TestProductRepository
        {
            Product = new Product
            {
                Identifier = "product",
                SupportedIncentives = SupportedIncentiveType.AmountPerUom,
            },
        };
        var service = CreateService(rebateRepository, productRepository);

        var result = service.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "rebate",
            ProductIdentifier = "product",
            Volume = 6m,
        });

        Assert.True(result.Success);
        Assert.Equal(24m, rebateRepository.StoredAmount);
    }

    private static RebateService CreateService(TestRebateRepository rebateRepository, TestProductRepository productRepository)
    {
        return new RebateService(
            rebateRepository,
            productRepository,
            new IIncentiveRebateCalculator[]
            {
                new FixedCashAmountCalculator(),
                new FixedRateRebateCalculator(),
                new AmountPerUomCalculator(),
            });
    }

    private sealed class TestRebateRepository : IRebateRepository
    {
        public Rebate Rebate { get; set; }

        public decimal StoredAmount { get; private set; }

        public bool StoreCalculationResultCalled { get; private set; }

        public Rebate GetRebate(string rebateIdentifier)
        {
            return Rebate;
        }

        public void StoreCalculationResult(Rebate rebate, decimal rebateAmount)
        {
            StoreCalculationResultCalled = true;
            StoredAmount = rebateAmount;
        }
    }

    private sealed class TestProductRepository : IProductRepository
    {
        public Product Product { get; set; }

        public Product GetProduct(string productIdentifier)
        {
            return Product;
        }
    }
}
