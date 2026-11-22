using DVLD.Application.Abstractions.Interfaces;
using DVLD.Application.Abstractions.Messaging;
using DVLD.Application.Abstractions.Storage;
using DVLD.Contracts.Persons;
using DVLD.Domain.Common;
using Microsoft.EntityFrameworkCore;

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

        public async Task<Result<PersonResponse>> Handle(
            GetPersonByNationalNoQuery request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.nationalNo))
                return Result<PersonResponse>.Failure(DomainErrors.erPerson.NationalNoRequired);

            string normalized = request.nationalNo.Trim().ToUpperInvariant();

            // Step 1: Get person info from the database first.
            var personResponseDto = await _dbContext.Persons
                .AsNoTracking()
                .Where(p => p.NationalNo.Number == normalized)
                .Select(p => new PersonResponse
                {
                    DateOfBirth = p.DateOfBirth,
                    City = p.Address.City,
                    CountryName = p.NationalityCountry.CountryName,
                    CountryId = p.NationalityCountryId,
                    CreatedAt = p.CreateAt,
                    ZipCode = p.Address.ZipCode,
                    Email = p.Email != null ? p.Email.Value : null,
                    FirstName = p.FullName.FirstName,
                    LastName = p.FullName.LastName,
                    SecondName = p.FullName.SecondName,
                    ThirdName = p.FullName.ThirdName,
                    Gender = (int)p.Gender,
                    ImagePath = p.ImagePath,
                    NationalNo = p.NationalNo.Number,
                    PersonId = p.Id,
                    Phone = p.Phone.PhoneNumber,
                    State = p.Address.State,
                    Street = p.Address.Street,
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (personResponseDto is null)
                return Result<PersonResponse>.Failure(DomainErrors.erPerson.NotFound);

            // Step 2: Get the image from storage if the person has an ImagePath.
            if (!string.IsNullOrWhiteSpace(personResponseDto.ImagePath))
            {
                StoredFileResult? file = await _fileStorageService.DownloadAsync(
                    personResponseDto.ImagePath,
                    cancellationToken);

                if (file is not null)
                {
                    await using (file.Content)
                    {
                        using var ms = new MemoryStream();
                        await file.Content.CopyToAsync(ms, cancellationToken);
                        personResponseDto.ImagePath = Convert.ToBase64String(ms.ToArray());
                    }
                }
                else
                {
                    personResponseDto.ImagePath = null;
                }
            }

            return Result<PersonResponse>.Success(personResponseDto);
        }
    }
}
