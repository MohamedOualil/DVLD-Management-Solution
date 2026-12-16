using DVLD.Application.Abstractions.Interfaces;
using DVLD.Application.Abstractions.Messaging;
using DVLD.Application.Abstractions.Storage;
using DVLD.Application.Common;
using DVLD.Contracts.Persons;
using DVLD.Domain.Common;

namespace DVLD.Application.Persons.GetPerson
{
    internal sealed class GetPersonQueryHandler : IQueryHandler<GetPersonQuery, PersonResponse>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly IFileStorageService _fileStorageService;

        public GetPersonQueryHandler(
            IApplicationDbContext applicationDbContext,
            IFileStorageService fileStorageService)
        {
            _dbContext = applicationDbContext;
            _fileStorageService = fileStorageService;
        }

        public Task<Result<PersonResponse>> Handle(
            GetPersonQuery request,
            CancellationToken cancellationToken)
        {
            if (request.personId <= 0)
                return Task.FromResult(Result<PersonResponse>.Failure(DomainErrors.erPerson.InvalidId));

            return QueryProjectionHelpers.GetSinglePersonAsync(
                _dbContext.Persons.Where(p => p.Id == request.personId),
                _fileStorageService,
                cancellationToken);
        }
    }
}
