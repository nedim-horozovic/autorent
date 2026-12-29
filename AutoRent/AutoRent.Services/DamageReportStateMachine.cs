using AutoRent.Model;
using AutoRent.Model.Exceptions;

namespace AutoRent.Services
{
    public static class DamageReportStateMachine
    {
        public static void EnsureTransition(DamageReportStatus from, DamageReportStatus to)
        {
            if (CanTransition(from, to))
            {
                return;
            }

            throw new ClinetException($"Damage report cannot change from {Format(from)} to {Format(to)}.");
        }

        public static bool CanTransition(DamageReportStatus from, DamageReportStatus to)
        {
            return (from, to) switch
            {
                (DamageReportStatus.Received, DamageReportStatus.InProgress) => true,
                (DamageReportStatus.InProgress, DamageReportStatus.Resolved) => true,
                _ => false
            };
        }

        public static string Format(DamageReportStatus status)
        {
            return status switch
            {
                DamageReportStatus.Received => "Received",
                DamageReportStatus.InProgress => "In progress",
                DamageReportStatus.Resolved => "Resolved",
                _ => status.ToString()
            };
        }

        public static string Format(DamageReportType type)
        {
            return type switch
            {
                DamageReportType.Malfunction => "Malfunction",
                DamageReportType.PhysicalDamage => "Physical damage",
                DamageReportType.FunctionalIssue => "Functional issue",
                _ => type.ToString()
            };
        }

        public static bool TryParseStatus(string? value, out DamageReportStatus status)
        {
            status = default;
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var normalized = value.Trim().Replace(" ", string.Empty);
            return Enum.TryParse(normalized, true, out status) && Enum.IsDefined(status);
        }

        public static bool TryParseType(string? value, out DamageReportType type)
        {
            type = default;
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var normalized = value.Trim().Replace(" ", string.Empty);
            return Enum.TryParse(normalized, true, out type) && Enum.IsDefined(type);
        }
    }
}
