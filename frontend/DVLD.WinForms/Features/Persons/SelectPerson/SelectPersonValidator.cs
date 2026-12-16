#nullable enable
using DVLD.Contracts.Validation;
using FluentValidation;

namespace DVLD.WinForms.Features.Persons.SelectPerson
{
    public sealed record SelectPersonQueryData(
        string SearchTerm,
        SelectPersonPresenter.SearchBy SearchBy);

    public sealed class SelectPersonValidator : AbstractValidator<SelectPersonQueryData>
    {
        public SelectPersonValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.SearchTerm)
                .Must(v => !string.IsNullOrWhiteSpace(v))
                .WithErrorCode("Person.SearchTermRequired")
                .WithMessage("Enter a person ID or national number.");

            RuleFor(x => x.SearchBy)
                .IsInEnum()
                .WithErrorCode("Person.InvalidSearchOption")
                .WithMessage("Select a valid search option.")
                .OverridePropertyName("SearchTerm");

            RuleFor(x => x.SearchTerm)
                .Must(v => int.TryParse(v, out int id) && id > 0)
                .WithErrorCode("Person.InvalidPersonId")
                .WithMessage("Enter a valid positive person ID.")
                .When(x => !string.IsNullOrWhiteSpace(x.SearchTerm) &&
                           x.SearchBy == SelectPersonPresenter.SearchBy.PersonId);

            RuleFor(x => x.SearchTerm)
                .Must(SharedValidationRules.IsValidNationalNo)
                .WithErrorCode("Person.NationalNoInvalidFormat")
                .WithMessage("National No must be 2-20 characters (letters, numbers, or hyphens) and include at least one letter.")
                .When(x => !string.IsNullOrWhiteSpace(x.SearchTerm) &&
                           x.SearchBy == SelectPersonPresenter.SearchBy.NationalNo);
        }
    }
}
