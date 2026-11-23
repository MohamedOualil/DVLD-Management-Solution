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

            var raw = await _dbContext.Persons
                .AsNoTracking()
                .Where(p => p.NationalNo.Number == normalized)
                .Select(p => new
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

            if (raw is null)
                return Result<PersonResponse>.Failure(DomainErrors.erPerson.NotFound);

            var personResponseDto = new PersonResponse
            {
                DateOfBirth = raw.DateOfBirth,
                City = raw.City,
                CountryName = raw.CountryName,
                CountryId = raw.CountryId,
                CreatedAt = raw.CreatedAt,
                ZipCode = raw.ZipCode,
                Email = raw.Email,
                FirstName = raw.FirstName,
                LastName = raw.LastName,
                SecondName = raw.SecondName,
                ThirdName = raw.ThirdName,
                Gender = raw.Gender,
                NationalNo = raw.NationalNo,
                PersonId = raw.PersonId,
                Phone = raw.Phone,
                State = raw.State,
                Street = raw.Street,
                Photo = await _fileStorageService.DownloadBytesAsync(raw.ImagePath, cancellationToken)
            };

            return Result<PersonResponse>.Success(personResponseDto);
        }
    }
}
