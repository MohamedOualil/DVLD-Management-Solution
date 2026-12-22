#nullable enable
using FluentValidation;
using System;

namespace DVLD.WinForms.Features.Tests.ScheduleTest
{
    public sealed record ScheduleTestData(DateTime AppointmentDate);

    public sealed class ScheduleTestValidator : AbstractValidator<ScheduleTestData>
    {
        public ScheduleTestValidator()
        {
            RuleFor(x => x.AppointmentDate)
                .Must(d => d > DateTime.UtcNow)
                .WithErrorCode("Appointment.PastDate")
                .WithMessage("Select a future appointment date and time.");
        }
    }
}
