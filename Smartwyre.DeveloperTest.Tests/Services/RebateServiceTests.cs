using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Services;

public class RebateServiceTests
{
    private readonly Mock<IRebateDataStore> _rebateDataStoreMock;
    private readonly Mock<IProductDataStore> _productDataStoreMock;
    private readonly Mock<IIncentiveCalculator> _calculatorMock;

    private readonly RebateService _service;

    public RebateServiceTests()
    {
        _rebateDataStoreMock = new Mock<IRebateDataStore>();
        _productDataStoreMock = new Mock<IProductDataStore>();
        _calculatorMock = new Mock<IIncentiveCalculator>();

        _service = new RebateService(
            _rebateDataStoreMock.Object,
            _productDataStoreMock.Object,
            [_calculatorMock.Object]
        );
    }

    [Fact]
    public void Calculate_ShouldReturnSuccessFalse_WhenNoCalculatorIsFound()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "rebate-1",
            ProductIdentifier = "product-1",
            Volume = 10
        };

        _rebateDataStoreMock
            .Setup(x => x.GetRebate(request.RebateIdentifier))
            .Returns(new Rebate { Incentive = IncentiveType.FixedRateRebate });

        _productDataStoreMock
            .Setup(x => x.GetProduct(request.ProductIdentifier))
            .Returns(new Product());

        _calculatorMock
            .Setup(x => x.IncentiveType)
            .Returns(IncentiveType.FixedCashAmount);

        // Act
        var result = _service.Calculate(request);

        // Assert
        Assert.False(result.Success);

        _calculatorMock.Verify(
            x => x.CanCalculate(It.IsAny<Rebate>(), It.IsAny<Product>(), It.IsAny<CalculateRebateRequest>()),
            Times.Never);

        _rebateDataStoreMock.Verify(
            x => x.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()),
            Times.Never);
    }

    [Fact]
    public void Calculate_ShouldReturnSuccessFalse_WhenCalculatorCannotCalculate()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "rebate-1",
            ProductIdentifier = "product-1",
            Volume = 5
        };

        var rebate = new Rebate
        {
            Incentive = IncentiveType.FixedCashAmount
        };

        var product = new Product();

        _rebateDataStoreMock
            .Setup(x => x.GetRebate(request.RebateIdentifier))
            .Returns(rebate);

        _productDataStoreMock
            .Setup(x => x.GetProduct(request.ProductIdentifier))
            .Returns(product);

        _calculatorMock
            .Setup(x => x.IncentiveType)
            .Returns(IncentiveType.FixedCashAmount);

        _calculatorMock
            .Setup(x => x.CanCalculate(rebate, product, request))
            .Returns(false);

        // Act
        var result = _service.Calculate(request);

        // Assert
        Assert.False(result.Success);

        _calculatorMock.Verify(
            x => x.Calculate(It.IsAny<Rebate>(), It.IsAny<Product>(), It.IsAny<CalculateRebateRequest>()),
            Times.Never);

        _rebateDataStoreMock.Verify(
            x => x.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()),
            Times.Never);
    }

    [Fact]
    public void Calculate_ShouldCalculateAndStoreRebate_WhenCalculatorIsValid()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "rebate-1",
            ProductIdentifier = "product-1",
            Volume = 10
        };

        var rebate = new Rebate
        {
            Incentive = IncentiveType.FixedCashAmount
        };

        var product = new Product();
        var calculatedAmount = 100m;

        _rebateDataStoreMock
            .Setup(x => x.GetRebate(request.RebateIdentifier))
            .Returns(rebate);

        _productDataStoreMock
            .Setup(x => x.GetProduct(request.ProductIdentifier))
            .Returns(product);

        _calculatorMock
            .Setup(x => x.IncentiveType)
            .Returns(IncentiveType.FixedCashAmount);

        _calculatorMock
            .Setup(x => x.CanCalculate(rebate, product, request))
            .Returns(true);

        _calculatorMock
            .Setup(x => x.Calculate(rebate, product, request))
            .Returns(calculatedAmount);

        // Act
        var result = _service.Calculate(request);

        // Assert
        Assert.True(result.Success);

        _calculatorMock.Verify(
            x => x.Calculate(rebate, product, request),
            Times.Once);

        _rebateDataStoreMock.Verify(
            x => x.StoreCalculationResult(rebate, calculatedAmount),
            Times.Once);
    }
}
