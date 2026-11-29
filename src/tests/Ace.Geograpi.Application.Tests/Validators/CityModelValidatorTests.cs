using Ace.Geograpi.Application.Validators;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Symbols;

namespace Ace.Geograpi.Application.Tests.Validators;

public sealed class CityModelValidatorTests
{
    private readonly IValidator<CityModel> cityModelValidator;

    public CityModelValidatorTests()
    {
        cityModelValidator = new CityModelValidator();
    }

    [Fact]
    internal void GivenValidateWhenDataIsValidThenAuditPasses()
    {
        // Arrange
        var city = new CityModel
        {
            Id = 0,
            CountryId = 1,
            Code = "ITROM",
            Name = "Rome",
            NameLocal = "Roma",
            GoogleId = string.Empty,
            Type = CityTypes.Capital
        };

        // Act
        var validationResult = cityModelValidator.TestValidate(city);

        // Assert
        validationResult.ShouldNotHaveAnyValidationErrors();
        validationResult.ShouldNotHaveValidationErrorFor(c => c.CountryId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Code);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Name);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.NameLocal);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.GoogleId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Type);
    }

    [Fact]
    internal void GivenValidateWhenCountryIdIsDefaultThenAuditFails()
    {
        // Arrange
        var city = new CityModel
        {
            Id = 0,
            CountryId = default,
            Code = "ITROM",
            Name = "Rome",
            NameLocal = "Roma",
            GoogleId = string.Empty,
            Type = CityTypes.Capital
        };

        // Act
        var validationResult = cityModelValidator.TestValidate(city);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(c => c.CountryId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Code);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Name);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.NameLocal);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.GoogleId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Type);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("itrom")]
    [InlineData("IT ROM")]
    [InlineData("ITRO")]
    [InlineData("ITROMA")]
    [InlineData("ITR1M")]
    [InlineData("I2ROM")]
    internal void GivenValidateWhenCodeIsInvalidThenAuditFails(string? code)
    {
        // Arrange
        var city = new CityModel
        {
            Id = 0,
            CountryId = 1,
            Code = code!,
            Name = "Rome",
            NameLocal = "Roma",
            GoogleId = string.Empty,
            Type = CityTypes.None
        };

        // Act
        var validationResult = cityModelValidator.TestValidate(city);

        // Assert
        validationResult.ShouldNotHaveValidationErrorFor(c => c.CountryId);
        validationResult.ShouldHaveValidationErrorFor(c => c.Code);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Name);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.NameLocal);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.GoogleId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Type);
    }

    [Fact]
    internal void GivenValidateWhenNameIsNullThenAuditFails()
    {
        // Arrange
        var city = new CityModel
        {
            Id = 0,
            CountryId = 1,
            Code = "ITROM",
            Name = null!,
            NameLocal = "Roma",
            GoogleId = string.Empty,
            Type = CityTypes.Capital
        };

        // Act
        var validationResult = cityModelValidator.TestValidate(city);

        // Assert
        validationResult.ShouldNotHaveValidationErrorFor(c => c.CountryId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Code);
        validationResult.ShouldHaveValidationErrorFor(c => c.Name);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.NameLocal);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.GoogleId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Type);
    }

    [Fact]
    internal void GivenValidateWhenNameIsEmptyThenAuditFails()
    {
        // Arrange
        var city = new CityModel
        {
            Id = 0,
            CountryId = 1,
            Code = "ITROM",
            Name = string.Empty,
            NameLocal = "Roma",
            GoogleId = string.Empty,
            Type = CityTypes.Capital
        };

        // Act
        var validationResult = cityModelValidator.TestValidate(city);

        // Assert
        validationResult.ShouldNotHaveValidationErrorFor(c => c.CountryId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Code);
        validationResult.ShouldHaveValidationErrorFor(c => c.Name);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.NameLocal);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.GoogleId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Type);
    }

    [Fact]
    internal void GivenValidateWhenNameIsTooLongThenAuditFails()
    {
        // Arrange
        var city = new CityModel
        {
            Id = 0,
            CountryId = 1,
            Code = "ITROM",
            Name = new string('*', Constraints.CityNameMaxLength + 1),
            NameLocal = "Roma",
            GoogleId = string.Empty,
            Type = CityTypes.Capital
        };

        // Act
        var validationResult = cityModelValidator.TestValidate(city);

        // Assert
        validationResult.ShouldNotHaveValidationErrorFor(c => c.CountryId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Code);
        validationResult.ShouldHaveValidationErrorFor(c => c.Name);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.NameLocal);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.GoogleId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Type);
    }

    [Fact]
    internal void GivenValidateWhenNameLocalIsEmptyThenAuditPasses()
    {
        // Arrange
        var city = new CityModel
        {
            Id = 0,
            CountryId = 1,
            Code = "ITROM",
            Name = "Rome",
            NameLocal = string.Empty,
            GoogleId = string.Empty,
            Type = CityTypes.Capital
        };

        // Act
        var validationResult = cityModelValidator.TestValidate(city);

        // Assert
        validationResult.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    internal void GivenValidateWhenNameLocalIsNullThenAuditFails()
    {
        // Arrange
        var city = new CityModel
        {
            Id = 0,
            CountryId = 1,
            Code = "ITROM",
            Name = "Rome",
            NameLocal = null!,
            GoogleId = string.Empty,
            Type = CityTypes.Capital
        };

        // Act
        var validationResult = cityModelValidator.TestValidate(city);

        // Assert
        validationResult.ShouldNotHaveValidationErrorFor(c => c.CountryId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Code);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Name);
        validationResult.ShouldHaveValidationErrorFor(c => c.NameLocal);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.GoogleId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Type);
    }

    [Fact]
    internal void GivenValidateWhenNameLocalIsTooLongThenAuditFails()
    {
        // Arrange
        var city = new CityModel
        {
            Id = 0,
            CountryId = 1,
            Code = "ITROM",
            Name = "Rome",
            NameLocal = new string('*', Constraints.CityNameLocalMaxLength + 1),
            GoogleId = string.Empty,
            Type = CityTypes.None
        };

        // Act
        var validationResult = cityModelValidator.TestValidate(city);

        // Assert
        validationResult.ShouldNotHaveValidationErrorFor(c => c.CountryId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Code);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Name);
        validationResult.ShouldHaveValidationErrorFor(c => c.NameLocal);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.GoogleId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Type);
    }

    [Fact]
    internal void GivenValidateWhenGoogleIdIsTooLongThenAuditFails()
    {
        // Arrange
        var city = new CityModel
        {
            Id = 0,
            CountryId = 1,
            Code = "ITROM",
            Name = "Rome",
            NameLocal = "Roma",
            GoogleId = new string('*', Constraints.CityGoogleIdMaxLength + 1),
            Type = CityTypes.None
        };

        // Act
        var validationResult = cityModelValidator.TestValidate(city);

        // Assert
        validationResult.ShouldNotHaveValidationErrorFor(c => c.CountryId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Code);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Name);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.NameLocal);
        validationResult.ShouldHaveValidationErrorFor(c => c.GoogleId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Type);
    }

    [Fact]
    internal void GivenValidateWhenTypeHasUndefinedFlagThenAuditFails()
    {
        // Arrange
        var city = new CityModel
        {
            Id = 0,
            CountryId = 1,
            Code = "ITROM",
            Name = "Rome",
            NameLocal = "Roma",
            GoogleId = string.Empty,
            Type = (CityTypes)(1 << 3)
        };

        // Act
        var validationResult = cityModelValidator.TestValidate(city);

        // Assert
        validationResult.ShouldNotHaveValidationErrorFor(c => c.CountryId);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Code);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.Name);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.NameLocal);
        validationResult.ShouldNotHaveValidationErrorFor(c => c.GoogleId);
        validationResult.ShouldHaveValidationErrorFor(c => c.Type);
    }
}
