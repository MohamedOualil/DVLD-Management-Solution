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

        public async Task<Result<PersonResponse>> Handle(
            GetPersonQuery request,
            CancellationToken cancellationToken)
        {
            if (request.personId <= 0)
                return Result<PersonResponse>.Failure(DomainErrors.erPerson.InvalidId);

            PersonResponse? person = await QueryProjectionHelpers.GetPersonResponseAsync(
                _dbContext,
                request.personId,
                cancellationToken);

            if (person is null)
                return Result<PersonResponse>.Failure(DomainErrors.erPerson.NotFound);

            // Get the image from storage if the person has an ImagePath.
            if (!string.IsNullOrWhiteSpace(person.ImagePath))
            {
                StoredFileResult? file = await _fileStorageService.DownloadAsync(
                    person.ImagePath,
                    cancellationToken);

                if (file is not null)
                {
                    await using (file.Content)
                    {
                        using var ms = new MemoryStream();
                        await file.Content.CopyToAsync(ms, cancellationToken);
                        person.ImagePath = Convert.ToBase64String(ms.ToArray());
                    }
                }
                else
                {
                    person.ImagePath = null;
                }
            }

            return Result<PersonResponse>.Success(person);
        }
    }
}
