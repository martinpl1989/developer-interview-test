using System;
using System.Collections.Generic;
using System.Linq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    private readonly IRebateRepository rebateRepository;
    private readonly IProductRepository productRepository;
    private readonly IReadOnlyDictionary<IncentiveType, IIncentiveRebateCalculator> calculators;

    public RebateService()
        : this(
            new RebateDataStore(),
            new ProductDataStore(),
            new IIncentiveRebateCalculator[]
            {
                new FixedCashAmountCalculator(),
                new FixedRateRebateCalculator(),
                new AmountPerUomCalculator(),
            })
    {
    }

    public RebateService(
        IRebateRepository rebateRepository,
        IProductRepository productRepository,
        IEnumerable<IIncentiveRebateCalculator> calculators)
    {
        this.rebateRepository = rebateRepository ?? throw new ArgumentNullException(nameof(rebateRepository));
        this.productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        this.calculators = (calculators ?? throw new ArgumentNullException(nameof(calculators)))
            .ToDictionary(calculator => calculator.IncentiveType);
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        Rebate rebate = rebateRepository.GetRebate(request.RebateIdentifier);

        if (rebate == null || !calculators.TryGetValue(rebate.Incentive, out IIncentiveRebateCalculator calculator))
        {
            return new CalculateRebateResult { Success = false };
        }

        Product product = productRepository.GetProduct(request.ProductIdentifier);

        if (!calculator.TryCalculate(rebate, product, request, out decimal rebateAmount))
        {
            return new CalculateRebateResult { Success = false };
        }

        rebateRepository.StoreCalculationResult(rebate, rebateAmount);

        return new CalculateRebateResult { Success = true };
    }
}
