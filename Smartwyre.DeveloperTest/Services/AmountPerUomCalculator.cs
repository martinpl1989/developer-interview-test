using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class AmountPerUomCalculator : IIncentiveRebateCalculator
{
    public IncentiveType IncentiveType => IncentiveType.AmountPerUom;

    public bool TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request, out decimal rebateAmount)
    {
        rebateAmount = 0m;

        if (rebate == null || product == null)
        {
            return false;
        }

        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom))
        {
            return false;
        }

        if (rebate.Amount <= 0 || request.Volume <= 0)
        {
            return false;
        }

        rebateAmount = rebate.Amount * request.Volume;
        return true;
    }
}