using System.Collections.Generic;
using System.Linq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    private readonly IProductDataStore _productDataStore;
    private readonly IRebateDataStore _rebateDataStore;
    private readonly IEnumerable<IIncentiveCalculator> _calculators;

    public RebateService(IRebateDataStore rebateDataStore, IProductDataStore productDataStore, IEnumerable<IIncentiveCalculator> calculators)
    {
        _calculators = calculators;
        _productDataStore = productDataStore;
        _rebateDataStore = rebateDataStore;
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        var rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        var product = _productDataStore.GetProduct(request.ProductIdentifier);

        var result = new CalculateRebateResult();

        var calculator = _calculators.FirstOrDefault(c => c.IncentiveType == rebate?.Incentive);

        if (calculator == null || !calculator.CanCalculate(rebate, product, request))
        {
            result.Success = false;

            return result;
        }

        var rebateAmount = calculator.Calculate(rebate, product, request);

        _rebateDataStore.StoreCalculationResult(rebate, rebateAmount);

        result.Success = true;

        return result;
    }
}
