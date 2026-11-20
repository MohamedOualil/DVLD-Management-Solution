using DVLD.Application.Abstractions.Interfaces;
using DVLD.Application.Abstractions.Messaging;
using DVLD.Contracts.Administration;
using DVLD.Contracts.Enums;
using DVLD.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace DVLD.Application.Administration.GetServiceFees
{
    internal sealed class GetServiceFeesQueryHandler
        : IQueryHandler<GetServiceFeesQuery, List<ServiceFeeItemDto>>
    {
        private readonly IApplicationDbContext _dbContext;

        public GetServiceFeesQueryHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<List<ServiceFeeItemDto>>> Handle(
            GetServiceFeesQuery request,
            CancellationToken cancellationToken)
        {
            IQueryable<ServiceFeeItemDto>? query = request.Category switch
            {
                null => BuildApplicationServicesQuery()
                    .Concat(BuildTestExamsQuery())
                    .OrderBy(x => x.Category)
                    .ThenBy(x => x.Id),

                FeeCategory.ApplicationService => BuildApplicationServicesQuery()
                    .OrderBy(x => x.Id),

                FeeCategory.TestExam => BuildTestExamsQuery()
                    .OrderBy(x => x.Id),

                _ => null
            };
            if (query is null)
            {
                return Result<List<ServiceFeeItemDto>>.Success(new List<ServiceFeeItemDto>());
            }
            var items = await query.ToListAsync(cancellationToken);
            return Result<List<ServiceFeeItemDto>>.Success(items);
        }

        private IQueryable<ServiceFeeItemDto> BuildApplicationServicesQuery()
        {
            return _dbContext.ApplicationTypes
                .AsNoTracking()
                .Select(a => new ServiceFeeItemDto
                {
                    Id = a.Id,
                    Category = FeeCategory.ApplicationService,
                    Title = a.ApplicationTypeTitle,
                    Description =
                        a.Id == (int)ApplicationTypeEnum.NewLocalDrivingLicenseService
                            ? ApplicationServiceDescriptions.NewLocalDrivingLicense
                        : a.Id == (int)ApplicationTypeEnum.RenewDrivingLicenseService
                            ? ApplicationServiceDescriptions.RenewDrivingLicense
                        : a.Id == (int)ApplicationTypeEnum.Replacement_for_a_LostDrivingLicense
                            ? ApplicationServiceDescriptions.ReplacementForLostDrivingLicense
                        : a.Id == (int)ApplicationTypeEnum.Replacement_for_a_DamagedDrivingLicense
                            ? ApplicationServiceDescriptions.ReplacementForDamagedDrivingLicense
                        : a.Id == (int)ApplicationTypeEnum.ReleaseDetainedDrivingLicsense
                            ? ApplicationServiceDescriptions.ReleaseDetainedDrivingLicense
                        : a.Id == (int)ApplicationTypeEnum.NewInternationalLicense
                            ? ApplicationServiceDescriptions.NewInternationalLicense
                        : a.Id == (int)ApplicationTypeEnum.RetakeTest
                            ? ApplicationServiceDescriptions.RetakeTest
                        : ApplicationServiceDescriptions.Default,
                    Fees = a.ApplicationFees.Amount
                });
        }
            
        private IQueryable<ServiceFeeItemDto> BuildTestExamsQuery() 
        {
            return _dbContext.TestTypes
                .AsNoTracking()
                .Select(t => new ServiceFeeItemDto
                {
                    Id = t.Id,
                    Category = FeeCategory.TestExam,
                    Title = t.TestTypeTitle,
                    Description = t.TestTypeDescrption,
                    Fees = t.TestFees.Amount
                });
        }
    }
}
