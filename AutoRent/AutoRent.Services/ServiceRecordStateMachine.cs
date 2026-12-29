using AutoRent.Model;
using AutoRent.Model.Exceptions;

namespace AutoRent.Services
{
    public static class ServiceRecordStateMachine
    {
        public static void EnsureTransition(ServiceRecordStatus from, ServiceRecordStatus to)
        {
            if (CanTransition(from, to))
            {
                return;
            }

            throw new ClinetException($"Service record cannot change from {Format(from)} to {Format(to)}.");
        }

        public static bool CanTransition(ServiceRecordStatus from, ServiceRecordStatus to)
        {
            return from == ServiceRecordStatus.InService && to == ServiceRecordStatus.Completed;
        }

        public static string Format(ServiceRecordStatus status)
        {
            return status switch
            {
                ServiceRecordStatus.InService => "In Service",
                ServiceRecordStatus.Completed => "Completed",
                _ => status.ToString()
            };
        }

        public static bool TryParseStatus(string? value, out ServiceRecordStatus status)
        {
            status = default;
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var normalized = value.Trim().Replace(" ", string.Empty);
            return Enum.TryParse(normalized, true, out status) && Enum.IsDefined(status);
        }
    }
}
