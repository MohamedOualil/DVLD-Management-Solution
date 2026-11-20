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
                            ? "Initial application processing fee for a local driving license class."
                        : a.Id == (int)ApplicationTypeEnum.RenewDrivingLicenseService
                            ? "Administrative fee for renewing an expired local driving license."
                        : a.Id == (int)ApplicationTypeEnum.Replacement_for_a_LostDrivingLicense
                            ? "Issuing a duplicate credential after a reported loss."
                        : a.Id == (int)ApplicationTypeEnum.Replacement_for_a_DamagedDrivingLicense
                            ? "Reprinting an unreadable or physically damaged license card."
                        : a.Id == (int)ApplicationTypeEnum.ReleaseDetainedDrivingLicsense
                            ? "Clearance application fee required when releasing a detained license."
                        : a.Id == (int)ApplicationTypeEnum.NewInternationalLicense
                            ? "Issuance of an international driving permit linked to an active Class 3 license."
                        : a.Id == (int)ApplicationTypeEnum.RetakeTest
                            ? "Additional service fee charged when rescheduling a previously failed examination."
                        : "DVLD application service fee.",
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
