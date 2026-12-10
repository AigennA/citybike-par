using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class AgeValidatorBoundaryTests
{
    private readonly AgeValidator _validator = new();

    [Fact]
    public void IsAdult_Turns18TomorrowOnNewYearsDay_ReturnsFalse()
    {
        var birthDate = new DateOnly(2008, 1, 1);

        bool result = _validator.IsAdult(birthDate, new DateOnly(2025, 12, 31));

        Assert.False(result);
    }

    [Fact]
    public void IsAdult_Turns18TodayOnNewYearsDay_ReturnsTrue()
    {
        var birthDate = new DateOnly(2008, 1, 1);

        bool result = _validator.IsAdult(birthDate, new DateOnly(2026, 1, 1));

        Assert.True(result);
    }

    [Fact]
    public void IsAdult_Turns18TomorrowOnNewYearsEve_ReturnsFalse()
    {
        var birthDate = new DateOnly(2008, 12, 31);

        bool result = _validator.IsAdult(birthDate, new DateOnly(2026, 12, 30));

        Assert.False(result);
    }

    [Fact]
    public void IsAdult_Turns18TodayOnNewYearsEve_ReturnsTrue()
    {
        var birthDate = new DateOnly(2008, 12, 31);

        bool result = _validator.IsAdult(birthDate, new DateOnly(2026, 12, 31));

        Assert.True(result);
    }
}
