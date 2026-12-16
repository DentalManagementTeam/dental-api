using System.Globalization;
using FluentValidation;

namespace DMS.Application.Features.Dental;

// PatientDto and AppointmentDto are used for both create and partial update, so blank values are
// allowed here and only supplied values are checked. Create-only required fields live in the service.
public sealed class PatientDtoValidator : AbstractValidator<PatientDto>
{
    public PatientDtoValidator()
    {
        RuleFor(p => p.FirstName).MaximumLength(100);
        RuleFor(p => p.MiddleName).MaximumLength(100);
        RuleFor(p => p.LastName).MaximumLength(100);
        RuleFor(p => p.PreferredName).MaximumLength(100);
        RuleFor(p => p.Phone).MaximumLength(30).Matches(RequestRules.PhonePattern)
            .When(p => !string.IsNullOrWhiteSpace(p.Phone))
            .WithMessage("Mobile number may contain digits, spaces, +, -, and brackets only.");
        RuleFor(p => p.SecondaryPhone).MaximumLength(30).Matches(RequestRules.PhonePattern)
            .When(p => !string.IsNullOrWhiteSpace(p.SecondaryPhone))
            .WithMessage("Secondary phone may contain digits, spaces, +, -, and brackets only.");
        RuleFor(p => p.Email).MaximumLength(254).EmailAddress()
            .When(p => !string.IsNullOrWhiteSpace(p.Email))
            .WithMessage("Email address is not valid.");
        RuleFor(p => p.DateOfBirth)
            .Must(RequestRules.BeAPastOrTodayDate)
            .When(p => !string.IsNullOrWhiteSpace(p.DateOfBirth))
            .WithMessage("Date of birth must be a valid date that is not in the future.");
        RuleFor(p => p.Age).InclusiveBetween(0, 150);
        RuleFor(p => p.Address).MaximumLength(500);
        RuleFor(p => p.City).MaximumLength(100);
        RuleFor(p => p.District).MaximumLength(100);
        RuleFor(p => p.PostalCode).MaximumLength(20);
        RuleFor(p => p.NationalId).MaximumLength(50);
        RuleFor(p => p.InsuranceCoveragePercentage).InclusiveBetween(0, 100)
            .When(p => p.InsuranceCoveragePercentage.HasValue);
    }
}

public sealed class AppointmentDtoValidator : AbstractValidator<AppointmentDto>
{
    public AppointmentDtoValidator()
    {
        RuleFor(a => a.Date)
            .Must(RequestRules.BeAnIsoDate)
            .When(a => !string.IsNullOrWhiteSpace(a.Date))
            .WithMessage("Appointment date must use the format yyyy-MM-dd.");
        RuleFor(a => a.StartTime)
            .Must(RequestRules.BeATimeOfDay)
            .When(a => !string.IsNullOrWhiteSpace(a.StartTime))
            .WithMessage("Start time must use the format HH:mm.");
        RuleFor(a => a.EndTime)
            .Must(RequestRules.BeATimeOfDay)
            .When(a => !string.IsNullOrWhiteSpace(a.EndTime))
            .WithMessage("End time must use the format HH:mm.");
        RuleFor(a => a.DurationMinutes).InclusiveBetween(0, 1440);
        RuleFor(a => a.Notes).MaximumLength(4000);
        RuleFor(a => a.ChiefComplaint).MaximumLength(1000);
    }
}

internal static class RequestRules
{
    public const string PhonePattern = @"^[0-9+\-()\s]+$";

    private static readonly string[] TimeFormats = ["HH:mm", "H:mm", "HH:mm:ss"];

    public static bool BeAnIsoDate(string? value) =>
        DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    public static bool BeATimeOfDay(string? value) =>
        DateTime.TryParseExact(value, TimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    public static bool BeAPastOrTodayDate(string? value) =>
        DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
        && date.Date <= DateTime.UtcNow.Date.AddDays(1);
}
