using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Symbols;

namespace Ace.Geograpi.Application.Validators;

internal sealed class PlaceModelValidator : AbstractValidator<PlaceModel>
{
    public PlaceModelValidator()
    {
        RegisterRulesForCountryId();
        RegisterRulesForCode();
        RegisterRulesForName();
        RegisterRulesForNameDisplay();
        RegisterRulesForAddress();
        RegisterRulesForGoogleId();
        RegisterRulesForType();
        RegisterRulesForCategory();
        RegisterRulesForFeature();
    }

    private void RegisterRulesForCountryId()
    {
        RuleFor(place => place.CountryId)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(1);
    }

    private void RegisterRulesForCode()
    {
        RuleFor(place => place.Code)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MaximumLength(Constraints.PlaceCodeMaxLength);
    }

    private void RegisterRulesForName()
    {
        RuleFor(place => place.Name)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MaximumLength(Constraints.PlaceNameMaxLength);
    }

    private void RegisterRulesForNameDisplay()
    {
        RuleFor(place => place.NameDisplay)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MaximumLength(Constraints.PlaceNameMaxLength);
    }

    private void RegisterRulesForAddress()
    {
        RuleFor(place => place.Address)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .MaximumLength(Constraints.PlaceAddressMaxLength);
    }

    private void RegisterRulesForGoogleId()
    {
        RuleFor(place => place.GoogleId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .MaximumLength(Constraints.PlaceGoogleIdMaxLength);
    }

    private void RegisterRulesForType()
    {
        RuleFor(place => place.Type)
            .Cascade(CascadeMode.Stop)
            .IsInEnum();
    }

    private void RegisterRulesForCategory()
    {
        RuleFor(place => place.Category)
            .Cascade(CascadeMode.Stop)
            .IsInEnum();
    }

    private void RegisterRulesForFeature()
    {
        RuleFor(place => place.Feature)
            .Cascade(CascadeMode.Stop)
            .IsInEnum();
    }
}
