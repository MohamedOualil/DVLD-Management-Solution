using DVLD.Application.Abstractions.Interfaces;
using DVLD.Application.Abstractions.Messaging;
using DVLD.Application.Abstractions.Storage;
using DVLD.Application.Common;
using DVLD.Contracts.Persons;
using DVLD.Domain.Common;

namespace DVLD.Application.Persons.LookupPerson
{
    internal sealed class LookupPersonQueryHandler(
        IApplicationDbContext dbContext,
        IFileStorageService fileStorageService) : IQueryHandler<LookupPersonQuery, PersonResponse>
    {
        public Task<Result<PersonResponse>> Handle(LookupPersonQuery request, CancellationToken cancellationToken)
        {
            var matches = request.PersonId.HasValue
                ? dbContext.Persons.Where(p => p.Id == request.PersonId.Value)
                : dbContext.Persons.Where(p => p.NationalNo.Number == request.NationalNo);

            return QueryProjectionHelpers.GetSinglePersonAsync(matches, fileStorageService, cancellationToken);
        }
    }
}
