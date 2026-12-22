using DVLD.Contracts.InternationalLicenses;
using DVLD.Application.Abstractions.Interfaces;
using DVLD.Application.Abstractions.Messaging;
using DVLD.Application.Abstractions.Storage;
using DVLD.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DVLD.Application.InternationalDrivingLicenses.GetInternationalLicense
{
    internal sealed class GetInternationalLicenseQueryHandler : IQueryHandler<GetInternationalLicenseQuery, GetInternationalLicenseResponse>
    {

        private readonly IApplicationDbContext _dbContext;
        private readonly IFileStorageService _fileStorageService;

        public GetInternationalLicenseQueryHandler(
            IApplicationDbContext dbContext,
            IFileStorageService fileStorageService)
        {
            _dbContext = dbContext;
            _fileStorageService = fileStorageService;
        }
        public async Task<Result<GetInternationalLicenseResponse>> Handle(
            GetInternationalLicenseQuery request, 
            CancellationToken cancellationToken)
        {
            if (request.InternationalLicenseId <= 0)
                return Result<GetInternationalLicenseResponse>.Failure(DomainErrors.erInternationalLicense.InvalidId);


            var raw = await _dbContext.InternationalLicenses
                    .AsNoTracking()
                    .Where(i => i.Id == request.InternationalLicenseId)
                    .Select(i => new
                    {
                        DateOfBirth = i.Application.Person.DateOfBirth,
                        DriverId = i.DriverId,
                        ExpirationDate = i.ExpirationDate,
                        IsDetained = i.IsDetained,
                        IssueDate = i.IssueDate,
                        ApplicationId = i.ApplicationId,
                        FullName = i.Application.Person.FullName.FirstName + " " + i.Application.Person.FullName.LastName,
                        Gender = (int)i.Application.Person.Gender,
                        ImagePath = i.Application.Person.ImagePath,
                        InternationalLicenseId = i.Id,
                        IsActive = i.IsActive,
                        IssueReason = (DVLD.Contracts.Enums.IssueReasonEnum)i.IssueReason,
                        LicenseId = i.IssuedUsingLocalLicenseId,
                        NationalNo = i.Application.Person.NationalNo.Number,
                    })
                    .FirstOrDefaultAsync(cancellationToken);

            if (raw is null)
                return Result<GetInternationalLicenseResponse>.Failure(DomainErrors.erInternationalLicense.NotFound);

            var licenseResponse = new GetInternationalLicenseResponse
            {
                DateOfBirth = raw.DateOfBirth,
                DriverId = raw.DriverId,
                ExpirationDate = raw.ExpirationDate,
                IsDetained = raw.IsDetained,
                IssueDate = raw.IssueDate,
                ApplicationId = raw.ApplicationId,
                FullName = raw.FullName,
                Gender = raw.Gender,
                Photo = await _fileStorageService.DownloadBytesAsync(raw.ImagePath, cancellationToken),
                InternationalLicenseId = raw.InternationalLicenseId,
                IsActive = raw.IsActive,
                IssueReason = raw.IssueReason,
                LicenseId = raw.LicenseId,
                NationalNo = raw.NationalNo
            };

            return Result<GetInternationalLicenseResponse>.Success(licenseResponse);

        }
    }
}
