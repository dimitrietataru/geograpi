using Ace.Geograpi.Application.Validators;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Symbols;

namespace Ace.Geograpi.Application.Tests.Validators;

public sealed class PlaceModelValidatorTests
{
    private readonly IValidator<PlaceModel> placeModelValidator;

    public PlaceModelValidatorTests()
    {
        placeModelValidator = new PlaceModelValidator();
    }

    [Fact]
    internal void GivenValidateWhenDataIsValidThenAuditPasses()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = "Peles Castle",
            NameDisplay = "Peles Castle",
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    internal void GivenValidateWhenCountryIdIsDefaultThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = default,
            Code = "8GQ79G5V+X3",
            Name = "Peles Castle",
            NameDisplay = "Peles Castle",
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.CountryId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1234567890ABCDEF*")]
    internal void GivenValidateWhenCodeIsInvalidThenAuditFails(string? code)
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = code!,
            Name = "Peles Castle",
            NameDisplay = "Peles Castle",
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.Code);
    }

    [Fact]
    internal void GivenValidateWhenNameIsNullThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = null!,
            NameDisplay = "Peles Castle",
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.Name);
    }

    [Fact]
    internal void GivenValidateWhenNameIsEmptyThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = string.Empty,
            NameDisplay = "Peles Castle",
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.Name);
    }

    [Fact]
    internal void GivenValidateWhenNameIsTooLongThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = new string('*', Constraints.PlaceNameMaxLength + 1),
            NameDisplay = "Peles Castle",
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.Name);
    }

    [Fact]
    internal void GivenValidateWhenNameDisplayIsNullThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = "Peles Castle",
            NameDisplay = null!,
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.NameDisplay);
    }

    [Fact]
    internal void GivenValidateWhenNameDisplayIsEmptyThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = "Peles Castle",
            NameDisplay = string.Empty,
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.NameDisplay);
    }

    [Fact]
    internal void GivenValidateWhenNameDisplayIsTooLongThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = "Peles Castle",
            NameDisplay = new string('*', Constraints.PlaceNameMaxLength + 1),
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.NameDisplay);
    }

    [Fact]
    internal void GivenValidateWhenAddressIsNullThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = "Peles Castle",
            NameDisplay = "Peles Castle",
            Address = null!,
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.Address);
    }

    [Fact]
    internal void GivenValidateWhenAddressIsTooLongThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = "Peles Castle",
            NameDisplay = "Peles Castle",
            Address = new string('*', Constraints.PlaceAddressMaxLength + 1),
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.Address);
    }

    [Fact]
    internal void GivenValidateWhenGoogleIdIsTooLongThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = "Peles Castle",
            NameDisplay = "Peles Castle",
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = new string('*', Constraints.PlaceGoogleIdMaxLength + 1),
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.GoogleId);
    }

    [Fact]
    internal void GivenValidateWhenTypeHasUndefinedFlagThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = "Peles Castle",
            NameDisplay = "Peles Castle",
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = (PlaceTypes)(1 << 4),
            Category = PlaceCategories.Castle,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.Type);
    }

    [Fact]
    internal void GivenValidateWhenCategoryIsUndefinedThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = "Peles Castle",
            NameDisplay = "Peles Castle",
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = (PlaceCategories)999,
            Feature = PlaceFeature.Landmark
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.Category);
    }

    [Fact]
    internal void GivenValidateWhenFeatureHasUndefinedFlagThenAuditFails()
    {
        // Arrange
        var place = new PlaceModel
        {
            Id = 0,
            CountryId = 1,
            Code = "8GQ79G5V+X3",
            Name = "Peles Castle",
            NameDisplay = "Peles Castle",
            Address = "Aleea Pelesului 2, 106100 Sinaia, Romania",
            GoogleId = string.Empty,
            Type = PlaceTypes.Culture,
            Category = PlaceCategories.Castle,
            Feature = (PlaceFeature)(1 << 3)
        };

        // Act
        var validationResult = placeModelValidator.TestValidate(place);

        // Assert
        validationResult.ShouldHaveValidationErrorFor(p => p.Feature);
    }
}
