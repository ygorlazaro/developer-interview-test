using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Services.Incentives;

public class FixedRateRebateCalculatorTests
{
    private readonly FixedRateRebateCalculator _calculator;

    public FixedRateRebateCalculatorTests()
    {
        _calculator = new FixedRateRebateCalculator();
    }

    [Fact]
    public void CanCalculate_ShouldReturnTrue_WhenAllDataIsValid()
    {
        var rebate = new Rebate
        {
            Incentive = IncentiveType.FixedRateRebate,
            Percentage = 0.1m
        };

        var product = new Product
        {
            Price = 100,
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };

        var request = new CalculateRebateRequest
        {
            Volume = 10
        };

        var result = _calculator.CanCalculate(rebate, product, request);

        Assert.True(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CanCalculate_ShouldReturnFalse_WhenPercentageIsInvalid(decimal percentage)
    {
        var rebate = new Rebate
        {
            Percentage = percentage
        };

        var product = new Product
        {
            Price = 100,
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };

        var request = new CalculateRebateRequest { Volume = 10 };

        var result = _calculator.CanCalculate(rebate, product, request);

        Assert.False(result);
    }

    [Fact]
    public void Calculate_ShouldReturnCorrectRebateAmount()
    {
        var rebate = new Rebate { Percentage = 0.2m };
        var product = new Product { Price = 50 };
        var request = new CalculateRebateRequest { Volume = 4 };

        var result = _calculator.Calculate(rebate, product, request);

        Assert.Equal(40, result);
    }
}
