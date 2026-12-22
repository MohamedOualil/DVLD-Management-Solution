using DVLD.Application.Abstractions;
using DVLD.Application.Common;
using DVLD.Contracts.Enums;
using DVLD.Domain.Common;

namespace DVLD.Application.Persons.GetAllPerson
{
    public sealed class GetAllPersonQueryValidator : IValidate<GetAllPersonQuery>
    {
        public Result Validate(GetAllPersonQuery request)
        {
            List<Error> errors = new(3);

            Result pagination = QueryProjectionHelpers.ValidatePagination(request.PageNumber, request.PageSize);
            if (pagination.IsFailure)
                errors.AddRange(pagination.Errors);

            if (request.Gender.HasValue && !Enum.IsDefined(typeof(Gender), request.Gender.Value))
                errors.Add(DomainErrors.erPerson.InvalidGender);

            return errors.Count > 0 ? Result.Failure(errors) : Result.Success();
        }
    }
}
