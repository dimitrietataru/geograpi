using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Symbols;

namespace Ace.Geograpi.Application.Validators;

internal sealed class RegionModelValidator : AbstractValidator<RegionModel>
{
    public RegionModelValidator()
    {
        RegisterRulesForCountryId();
        RegisterRulesForCapitalCityId();
        RegisterRulesForCode();
        RegisterRulesForCodeShort();
        RegisterRulesForName();
        RegisterRulesForNameLocal();
        RegisterRulesForNameLong();
        RegisterRulesForGoogleId();
    }

    private void RegisterRulesForCountryId()
    {
        RuleFor(region => region.CountryId)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(1);
    }

    private void RegisterRulesForCapitalCityId()
    {
        RuleFor(region => region.CapitalCityId)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(1)
            .When(region => region.CapitalCityId is not null, ApplyConditionTo.CurrentValidator);
    }

    private void RegisterRulesForCode()
    {
        RuleFor(region => region.Code)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MaximumLength(Constraints.RegionCodeMaxLength);
    }

    private void RegisterRulesForCodeShort()
    {
        RuleFor(region => region.CodeShort)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MaximumLength(Constraints.RegionCodeMaxLength);
    }

    private void RegisterRulesForName()
    {
        RuleFor(region => region.Name)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MaximumLength(Constraints.RegionNameMaxLength);
    }

    private void RegisterRulesForNameLocal()
    {
        RuleFor(region => region.NameLocal)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .MaximumLength(Constraints.RegionNameMaxLength);
    }

    private void RegisterRulesForNameLong()
    {
        RuleFor(region => region.NameLong)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .MaximumLength(Constraints.RegionNameMaxLength);
    }

    private void RegisterRulesForGoogleId()
    {
        RuleFor(region => region.GoogleId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .MaximumLength(Constraints.RegionGoogleIdMaxLength);
    }
}
