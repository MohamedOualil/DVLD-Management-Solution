using DVLD.Contracts.Enums;

namespace DVLD.Application.Administration
{
    internal static class ApplicationServiceDescriptions
    {
        public const string NewLocalDrivingLicense =
            "Initial application processing fee for a local driving license class.";

        public const string RenewDrivingLicense =
            "Administrative fee for renewing an expired local driving license.";

        public const string ReplacementForLostDrivingLicense =
            "Issuing a duplicate credential after a reported loss.";

        public const string ReplacementForDamagedDrivingLicense =
            "Reprinting an unreadable or physically damaged license card.";

        public const string ReleaseDetainedDrivingLicense =
            "Clearance application fee required when releasing a detained license.";

        public const string NewInternationalLicense =
            "Issuance of an international driving permit linked to an active Class 3 license.";

        public const string RetakeTest =
            "Additional service fee charged when rescheduling a previously failed examination.";

        public const string Default = "DVLD application service fee.";

        public static string Get(int id) => id switch
        {
            (int)ApplicationTypeEnum.NewLocalDrivingLicenseService => NewLocalDrivingLicense,
            (int)ApplicationTypeEnum.RenewDrivingLicenseService => RenewDrivingLicense,
            (int)ApplicationTypeEnum.Replacement_for_a_LostDrivingLicense => ReplacementForLostDrivingLicense,
            (int)ApplicationTypeEnum.Replacement_for_a_DamagedDrivingLicense => ReplacementForDamagedDrivingLicense,
            (int)ApplicationTypeEnum.ReleaseDetainedDrivingLicsense => ReleaseDetainedDrivingLicense,
            (int)ApplicationTypeEnum.NewInternationalLicense => NewInternationalLicense,
            (int)ApplicationTypeEnum.RetakeTest => RetakeTest,
            _ => Default
        };
    }
}
