#nullable enable
using FluentValidation;

namespace DVLD.WinForms.Features.Tests.RecordTestResult
{
    public sealed record RecordTestResultData(bool? Passed, string Notes);

    public sealed class RecordTestResultValidator : AbstractValidator<RecordTestResultData>
    {
        public RecordTestResultValidator()
        {
            RuleFor(x => x.Passed)
                .NotNull()
                .WithErrorCode("TestResult.OutcomeRequired")
                .WithMessage("Select Pass or Fail before saving.");
        }
    }
}
