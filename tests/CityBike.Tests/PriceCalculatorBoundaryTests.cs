using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class PriceCalculatorBoundaryTests
{
    private readonly PriceCalculator _calculator = new();

    [Fact]
    public void Calculate_119Seconds_Returns15()
    {
        decimal price = _calculator.Calculate(119);

        Assert.Equal(15m, price);
    }

    [Fact]
    public void Calculate_120Seconds_Returns15()
    {
        decimal price = _calculator.Calculate(120);

        Assert.Equal(15m, price);
    }

    [Fact]
    public void Calculate_121Seconds_Returns17_5()
    {
        decimal price = _calculator.Calculate(121);

        Assert.Equal(17.5m, price);
    }

    [Fact]
    public void Calculate_95Minutes_Returns247_5()
    {
        decimal price = _calculator.Calculate(95 * 60);

        Assert.Equal(247.5m, price);
    }

    [Fact]
    public void Calculate_95MinutesAnd1Second_ReturnsMaxPrice()
    {
        decimal price = _calculator.Calculate(95 * 60 + 1);

        Assert.Equal(PriceCalculator.MaxPrice, price);
    }
}
