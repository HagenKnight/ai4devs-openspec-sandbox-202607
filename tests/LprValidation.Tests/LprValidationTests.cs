using LprValidation;
using Xunit;

namespace LprValidation.Tests;

public class LprValidationTests
{
    private readonly LprValidation _validator = new();

    [Theory]
    // licensePlate, expectedIsValid, expectedVehicleType
    [InlineData("RT234", false, VehicleType.None)]
    [InlineData("RT23", false, VehicleType.None)]
    [InlineData("RÑ23", false, VehicleType.None)]
    [InlineData("2RT3", false, VehicleType.None)]
    [InlineData("ABÓ123", false, VehicleType.None)]
    [InlineData("AB$123", false, VehicleType.None)]
    [InlineData("ABÔ123", false, VehicleType.None)]
    [InlineData("abc234", false, VehicleType.None)]
    [InlineData("ABC234", true, VehicleType.Car)]
    [InlineData("ABC23", true, VehicleType.Motorcycle)]
    [InlineData("ABC23T", true, VehicleType.Motorcycle)]
    public void ValidatePlateFormat_ReturnsExpectedResult(
        string licensePlate,
        bool expectedIsValid,
        VehicleType expectedVehicleType)
    {
        ValidLicense result = _validator.ValidatePlateFormat(licensePlate);

        Assert.Equal(expectedIsValid, result.IsValid);
        Assert.Equal(expectedVehicleType, result.VehicleType);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void ValidatePlateFormat_NullOrEmpty_IsInvalid(string? licensePlate)
    {
        ValidLicense result = _validator.ValidatePlateFormat(licensePlate);

        Assert.False(result.IsValid);
        Assert.Equal(VehicleType.None, result.VehicleType);
    }
}
