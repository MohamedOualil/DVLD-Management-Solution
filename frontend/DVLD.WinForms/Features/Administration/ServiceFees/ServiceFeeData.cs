#nullable enable
using DVLD.Contracts.Enums;

namespace DVLD.WinForms.Features.Administration.ServiceFees
{
    public sealed record ServiceFeeData(
        string Title,
        string Amount,
        string Description,
        FeeCategory Category);
}
