using DVLD.Application.Abstractions.Messaging;
using DVLD.Contracts.Persons;
using DVLD.Contracts.Validation;
using DVLD.Domain.Common;
using FluentValidation;
using System.Globalization;

namespace DVLD.Application.Persons.LookupPerson
{
    public sealed record LookupPersonQuery : IQuery<PersonResponse>
    {
        public int? PersonId { get; }
        public string? NationalNo { get; }

        public LookupPersonQuery(string? query)
        {
            string value = query?.Trim() ?? string.Empty;

            if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int id) && id > 0)
            {
                PersonId = id;
                return;
            }

            if (SharedValidationRules.IsValidNationalNo(value))
                NationalNo = value.ToUpperInvariant();
        }
    }

    internal sealed class LookupPersonQueryValidator : AbstractValidator<LookupPersonQuery>
    {
        public LookupPersonQueryValidator()
        {
            RuleFor(x => x)
                .Must(x => x.PersonId.HasValue || x.NationalNo is not null)
                .WithErrorCode(DomainErrors.erPerson.InvalidLookup.code)
                .WithMessage(DomainErrors.erPerson.InvalidLookup.Name)
                .OverridePropertyName("Query");
        }
    }
}
