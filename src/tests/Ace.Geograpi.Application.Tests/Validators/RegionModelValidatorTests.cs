using Ace.Geograpi.Application.Validators;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Symbols;

namespace Ace.Geograpi.Application.Tests.Validators;

public sealed class RegionModelValidatorTests
{
    private readonly IValidator<RegionModel> regionModelValidator;

    public RegionModelValidatorTests()
    {
        regionModelValidator = new RegionModelValidator();
    }

    [Fact]
    internal void GivenValidateWhenDataIsValidThenAuditPasses()
    {
        // Arrange
        var region = new RegionModel
        {
            Id = 0,
            CountryId = 1,
            CapitalCityId = 1,
            Code = "RO-BV",
            CodeShort = "BV",
            Name = "Brasov",
            NameLocal = "Brașov",
            NameLong = "Brasov County",
            GoogleId = string.Empty
        };

        // Act
        var validationResult = regionModelValidator.TestValidate(region);

        // Assert
        validationResult.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    internal void GivenValidateWhenCapitalCityIdIsNullThenAuditPasses()
    {
        // Arrange
        var region = new RegionModel
        {
            Id = 0,
            CountryId = 1,
            CapitalCityId = null,
            Code = "RO-BV",
            CodeShort = "BV",
            Name = "Brasov",
            NameLocal = "Brașov",
            NameLong = "Brasov County",
            GoogleId = string.Empty
        };

        // Act
        var validationResult = regionModelValidator.TestValidate(region);

        // Assert
        validationResult.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    internal void GivenValidateWhenCountryIdIsDefaultThenAuditFails()
    {
        // Arrange
        var region = new RegionModel
        {
            Id = 0,
            CountryId = default,
            CapitalCityId = 1,
            Code = "RO-BV",
            CodeShort = "BV",
            Name = "Brasov",
            NameLocal = "Brașov",
            NameLong = "Brasov County",
            GoogleId = string.Empty
        };

        // Act
        var validationResult = regionModelValidator.TestValidate(region);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(r => r.CountryId);
    }

    [Fact]
    internal void GivenValidateWhenCapitalCityIdIsZeroThenAuditFails()
    {
        // Arrange
        var region = new RegionModel
        {
            Id = 0,
            CountryId = 1,
            CapitalCityId = 0,
            Code = "RO-BV",
            CodeShort = "BV",
            Name = "Brasov",
            NameLocal = "Brașov",
            NameLong = "Brasov County",
            GoogleId = string.Empty
        };

        // Act
        var validationResult = regionModelValidator.TestValidate(region);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(r => r.CapitalCityId);
    }

    [Fact]
    internal void GivenValidateWhenCodeIsInvalidThenAuditFails()
    {
        // Arrange
        var region = new RegionModel
        {
            Id = 0,
            CountryId = 1,
            CapitalCityId = 1,
            Code = string.Empty,
            CodeShort = "BV",
            Name = "Brasov",
            NameLocal = "Brașov",
            NameLong = "Brasov County",
            GoogleId = string.Empty
        };

        // Act
        var validationResult = regionModelValidator.TestValidate(region);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(r => r.Code);
    }

    [Fact]
    internal void GivenValidateWhenCodeShortIsInvalidThenAuditFails()
    {
        // Arrange
        var region = new RegionModel
        {
            Id = 0,
            CountryId = 1,
            CapitalCityId = 1,
            Code = "RO-BV",
            CodeShort = string.Empty,
            Name = "Brasov",
            NameLocal = "Brașov",
            NameLong = "Brasov County",
            GoogleId = string.Empty
        };

        // Act
        var validationResult = regionModelValidator.TestValidate(region);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(r => r.CodeShort);
    }

    [Fact]
    internal void GivenValidateWhenNameIsInvalidThenAuditFails()
    {
        // Arrange
        var region = new RegionModel
        {
            Id = 0,
            CountryId = 1,
            CapitalCityId = 1,
            Code = "RO-BV",
            CodeShort = "BV",
            Name = string.Empty,
            NameLocal = "Brașov",
            NameLong = "Brasov County",
            GoogleId = string.Empty
        };

        // Act
        var validationResult = regionModelValidator.TestValidate(region);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(r => r.Name);
    }

    [Fact]
    internal void GivenValidateWhenNameIsTooLongThenAuditFails()
    {
        // Arrange
        var region = new RegionModel
        {
            Id = 0,
            CountryId = 1,
            CapitalCityId = 1,
            Code = "RO-BV",
            CodeShort = "BV",
            Name = new string('*', Constraints.RegionNameMaxLength + 1),
            NameLocal = "Brașov",
            NameLong = "Brasov County",
            GoogleId = string.Empty
        };

        // Act
        var validationResult = regionModelValidator.TestValidate(region);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(r => r.Name);
    }

    [Fact]
    internal void GivenValidateWhenNameLocalAndNameLongAreEmptyThenAuditPasses()
    {
        // Arrange
        var region = new RegionModel
        {
            Id = 0,
            CountryId = 1,
            CapitalCityId = 1,
            Code = "RO-BV",
            CodeShort = "BV",
            Name = "Brasov",
            NameLocal = string.Empty,
            NameLong = string.Empty,
            GoogleId = string.Empty
        };

        // Act
        var validationResult = regionModelValidator.TestValidate(region);

        // Assert
        validationResult.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    internal void GivenValidateWhenGoogleIdIsInvalidThenAuditFails()
    {
        // Arrange
        var region = new RegionModel
        {
            Id = 0,
            CountryId = 1,
            CapitalCityId = 1,
            Code = "RO-BV",
            CodeShort = "BV",
            Name = "Brasov",
            NameLocal = "Brașov",
            NameLong = "Brasov County",
            GoogleId = new string('*', Constraints.RegionGoogleIdMaxLength + 1)
        };

        // Act
        var validationResult = regionModelValidator.TestValidate(region);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(r => r.GoogleId);
    }
}
