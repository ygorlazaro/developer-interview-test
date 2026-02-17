using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Services.Incentives;

public class FixedCashAmountCalculatorTests
{
    private readonly FixedCashAmountCalculator _calculator = new();

    [Fact]
    public void CanCalculate_ShouldReturnTrue_WhenAllDataIsValid()
    {
        var rebate = new Rebate
        {
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 100
        };

        var product = new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };

        var request = new CalculateRebateRequest();

        var result = _calculator.CanCalculate(rebate, product, request);

        Assert.True(result);
    }

    [Fact]
    public void CanCalculate_ShouldReturnFalse_WhenRebateIsNull()
    {
        var product = new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };

        var result = _calculator.CanCalculate(null, product, new CalculateRebateRequest());

        Assert.False(result);
    }

    [Fact]
    public void CanCalculate_ShouldReturnFalse_WhenProductDoesNotSupportIncentive()
    {
        var rebate = new Rebate
        {
            Amount = 100
        };

        var product = new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };

        var result = _calculator.CanCalculate(rebate, product, new CalculateRebateRequest());

        Assert.False(result);
    }

    [Fact]
    public void Calculate_ShouldReturnFixedAmount()
    {
        var rebate = new Rebate
        {
            Amount = 50
        };

        var product = new Product();
        var request = new CalculateRebateRequest();

        var result = _calculator.Calculate(rebate, product, request);

        Assert.Equal(50, result);
    }
}
