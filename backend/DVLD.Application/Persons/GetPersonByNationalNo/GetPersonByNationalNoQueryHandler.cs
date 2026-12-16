using DVLD.Application.Abstractions.Interfaces;
using DVLD.Application.Abstractions.Messaging;
using DVLD.Application.Abstractions.Storage;
using DVLD.Application.Common;
using DVLD.Contracts.Persons;
using DVLD.Domain.Common;

namespace DVLD.Application.Persons.GetPersonByNationalNo
{
    internal sealed class GetPersonByNationalNoQueryHandler : IQueryHandler<GetPersonByNationalNoQuery, PersonResponse>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly IFileStorageService _fileStorageService;

        public GetPersonByNationalNoQueryHandler(
            IApplicationDbContext applicationDbContext,
            IFileStorageService fileStorageService)
        {
            _dbContext = applicationDbContext;
            _fileStorageService = fileStorageService;
        }

        public Task<Result<PersonResponse>> Handle(
            GetPersonByNationalNoQuery request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.nationalNo))
                return Task.FromResult(Result<PersonResponse>.Failure(DomainErrors.erPerson.NationalNoRequired));

            string normalized = request.nationalNo.Trim().ToUpperInvariant();

            return QueryProjectionHelpers.GetSinglePersonAsync(
                _dbContext.Persons.Where(p => p.NationalNo.Number == normalized),
                _fileStorageService,
                cancellationToken);
        }
    }
}
