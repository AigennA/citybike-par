using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class AgeValidatorBoundaryTests
{
    private readonly AgeValidator _validator = new();

    [Fact]
    public void IsAdult_Turns18OnNewYearsDay_IsNotAdultOnNewYearsEve()
    {
        var birthDate = new DateOnly(2008, 1, 1);

        bool result = _validator.IsAdult(birthDate, new DateOnly(2025, 12, 31));

        Assert.False(result);
    }

    [Fact]
    public void IsAdult_Turns18OnNewYearsDay_IsAdultOnNewYearsDay()
    {
        var birthDate = new DateOnly(2008, 1, 1);

        bool result = _validator.IsAdult(birthDate, new DateOnly(2026, 1, 1));

        Assert.True(result);
    }

    [Fact]
    public void IsAdult_Turns18OnNewYearsEve_IsNotAdultDayBefore()
    {
        var birthDate = new DateOnly(2008, 12, 31);

        bool result = _validator.IsAdult(birthDate, new DateOnly(2026, 12, 30));

        Assert.False(result);
    }

    [Fact]
    public void IsAdult_Turns18OnNewYearsEve_IsAdultOnNewYearsEve()
    {
        var birthDate = new DateOnly(2008, 12, 31);

        bool result = _validator.IsAdult(birthDate, new DateOnly(2026, 12, 31));

        Assert.True(result);
    }
}
