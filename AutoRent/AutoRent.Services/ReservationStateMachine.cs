using AutoRent.Model;
using AutoRent.Model.Exceptions;

namespace AutoRent.Services
{
    public static class ReservationStateMachine
    {
        public static void EnsureTransition(ReservationStatus from, ReservationStatus to)
        {
            if (CanTransition(from, to))
            {
                return;
            }

            throw new ClinetException($"Reservation cannot change from {from} to {to}.");
        }

        public static bool CanTransition(ReservationStatus from, ReservationStatus to)
        {
            return (from, to) switch
            {
                (ReservationStatus.Pending, ReservationStatus.Confirmed) => true,
                (ReservationStatus.Pending, ReservationStatus.Cancelled) => true,
                (ReservationStatus.Confirmed, ReservationStatus.Active) => true,
                (ReservationStatus.Confirmed, ReservationStatus.Cancelled) => true,
                (ReservationStatus.Active, ReservationStatus.Completed) => true,
                _ => false
            };
        }

        public static bool BlocksPeriod(ReservationStatus status)
        {
            return status == ReservationStatus.Pending
                || status == ReservationStatus.Confirmed
                || status == ReservationStatus.Active;
        }
    }
}
