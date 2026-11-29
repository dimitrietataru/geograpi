using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Symbols;

namespace Ace.Geograpi.Application.Validators;

internal sealed class CityModelValidator : AbstractValidator<CityModel>
{
    public CityModelValidator()
    {
        RegisterRulesForCountryId();
        RegisterRulesForCode();
        RegisterRulesForName();
        RegisterRulesForNameLocal();
        RegisterRulesForGoogleId();
        RegisterRulesForType();
    }

    private void RegisterRulesForCountryId()
    {
        RuleFor(city => city.CountryId)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(1);
    }

    private void RegisterRulesForCode()
    {
        RuleFor(city => city.Code)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MaximumLength(Constraints.CityCodeMaxLength)
            .Matches("^[A-Z]{2}[A-Z2-9]{3}$");
    }

    private void RegisterRulesForName()
    {
        RuleFor(city => city.Name)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MaximumLength(Constraints.CityNameMaxLength);
    }

    private void RegisterRulesForNameLocal()
    {
        RuleFor(city => city.NameLocal)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .MaximumLength(Constraints.CityNameLocalMaxLength);
    }

    private void RegisterRulesForGoogleId()
    {
        RuleFor(city => city.GoogleId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .MaximumLength(Constraints.CityGoogleIdMaxLength);
    }

    private void RegisterRulesForType()
    {
        RuleFor(city => city.Type)
            .Cascade(CascadeMode.Stop)
            .IsInEnum();
    }
}
