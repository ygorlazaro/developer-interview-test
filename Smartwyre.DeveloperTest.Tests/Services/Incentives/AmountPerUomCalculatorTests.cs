using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Services.Incentives;

public class AmountPerUomCalculatorTests
{
    private readonly AmountPerUomCalculator _calculator;

    public AmountPerUomCalculatorTests()
    {
        _calculator = new AmountPerUomCalculator();
    }

    [Fact]
    public void CanCalculate_ShouldReturnTrue_WhenAllDataIsValid()
    {
        var rebate = new Rebate
        {
            Amount = 5
        };

        var product = new Product
        {
            SupportedIncentives = SupportedIncentiveType.AmountPerUom
        };

        var request = new CalculateRebateRequest
        {
            Volume = 10
        };

        var result = _calculator.CanCalculate(rebate, product, request);

        Assert.True(result);
    }

    [Fact]
    public void CanCalculate_ShouldReturnFalse_WhenVolumeIsZero()
    {
        var rebate = new Rebate { Amount = 5 };
        var product = new Product
        {
            SupportedIncentives = SupportedIncentiveType.AmountPerUom
        };

        var request = new CalculateRebateRequest { Volume = 0 };

        var result = _calculator.CanCalculate(rebate, product, request);

        Assert.False(result);
    }

    [Fact]
    public void Calculate_ShouldReturnCorrectAmount()
    {
        var rebate = new Rebate { Amount = 3 };
        var request = new CalculateRebateRequest { Volume = 7 };

        var result = _calculator.Calculate(rebate, new Product(), request);

        Assert.Equal(21, result);
    }
}
