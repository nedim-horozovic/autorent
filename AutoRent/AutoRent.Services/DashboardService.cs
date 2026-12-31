using AutoRent.Model;
using AutoRent.Model.Responses;
using AutoRent.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AutoRentDbContext _dbContext;

        public DashboardService(AutoRentDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DashboardResponse> GetAsync()
        {
            var today = DateTime.UtcNow.Date;
            var weekStart = StartOfWeek(today);
            var weekEnd = weekStart.AddDays(7);
            var monthStart = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var monthEnd = monthStart.AddMonths(1);

            var totalVehicles = await _dbContext.Vehicles.CountAsync();
            var availableVehicles = await _dbContext.Vehicles
                .CountAsync(v => v.Status == VehicleStatus.Available);
            var activeReservations = await _dbContext.Reservations
                .CountAsync(r => r.Status == ReservationStatus.Active);
            var pickupsThisWeek = await _dbContext.Reservations
                .CountAsync(r =>
                    r.StartAt >= weekStart
                    && r.StartAt < weekEnd
                    && (r.Status == ReservationStatus.Confirmed
                        || r.Status == ReservationStatus.Active
                        || r.Status == ReservationStatus.Completed));
            var monthReservations = await _dbContext.Reservations
                .AsNoTracking()
                .Include(r => r.Payment)
                .Where(r => r.Status != ReservationStatus.Cancelled)
                .ToListAsync();
            var monthRevenue = monthReservations
                .Where(r =>
                {
                    var amountDate = r.Payment?.Status == PaymentStatus.Completed
                        && r.Payment.PaidAt.HasValue
                        ? r.Payment.PaidAt.Value
                        : r.StartAt;
                    return amountDate >= monthStart && amountDate < monthEnd;
                })
                .Sum(ReservationRevenue);
            var openReports = await _dbContext.DamageReports
                .CountAsync(r =>
                    r.Status == DamageReportStatus.Received
                    || r.Status == DamageReportStatus.InProgress);

            var reservations = await _dbContext.Reservations
                .AsNoTracking()
                .Where(r =>
                    r.Status != ReservationStatus.Cancelled
                    && r.Status != ReservationStatus.Pending
                    && r.StartAt < weekEnd
                    && r.EndAt > weekStart)
                .Select(r => new { r.StartAt, r.EndAt })
                .ToListAsync();

            var weekDays = new List<DashboardDayResponse>();
            for (var day = weekStart; day < weekEnd; day = day.AddDays(1))
            {
                var nextDay = day.AddDays(1);
                weekDays.Add(new DashboardDayResponse
                {
                    Date = day,
                    Label = day.ToString("ddd"),
                    ReservationCount = reservations.Count(r => r.StartAt < nextDay && r.EndAt > day)
                });
            }

            var attention = new List<DashboardAttentionResponse>();

            var confirmed = await _dbContext.Reservations
                .AsNoTracking()
                .Include(r => r.Vehicle)
                .Include(r => r.User)
                .Where(r => r.Status == ReservationStatus.Confirmed)
                .OrderByDescending(r => r.CreatedAt)
                .Take(3)
                .ToListAsync();
            attention.AddRange(confirmed.Select(r => new DashboardAttentionResponse
            {
                Type = "Reservation",
                Id = r.Id,
                RelatedId = r.VehicleId,
                Title = $"Confirmed reservation #{r.Id}",
                Subtitle = $"{r.Vehicle.Name} · {r.User.FirstName} {r.User.LastName}",
                CreatedAt = r.CreatedAt
            }));

            var services = await _dbContext.ServiceRecords
                .AsNoTracking()
                .Include(s => s.Vehicle)
                .Where(s => s.Status == ServiceRecordStatus.InService)
                .OrderByDescending(s => s.CreatedAt)
                .Take(3)
                .ToListAsync();
            attention.AddRange(services.Select(s => new DashboardAttentionResponse
            {
                Type = "Service",
                Id = s.Id,
                RelatedId = s.VehicleId,
                Title = $"Vehicle in service: {s.Vehicle.Name}",
                Subtitle = s.Description,
                CreatedAt = s.CreatedAt
            }));

            var reports = await _dbContext.DamageReports
                .AsNoTracking()
                .Include(r => r.Reservation)
                .ThenInclude(r => r.Vehicle)
                .Where(r => r.Status == DamageReportStatus.Received)
                .OrderByDescending(r => r.CreatedAt)
                .Take(3)
                .ToListAsync();
            attention.AddRange(reports.Select(r => new DashboardAttentionResponse
            {
                Type = "DamageReport",
                Id = r.Id,
                RelatedId = r.Reservation.VehicleId,
                Title = $"New damage report #{r.Id}",
                Subtitle = r.Reservation.Vehicle.Name,
                CreatedAt = r.CreatedAt
            }));

            var users = await _dbContext.Users
                .AsNoTracking()
                .OrderByDescending(u => u.CreatedAt)
                .Take(3)
                .ToListAsync();
            attention.AddRange(users.Select(u => new DashboardAttentionResponse
            {
                Type = "User",
                Id = u.Id,
                Title = $"New user: {u.FirstName} {u.LastName}",
                Subtitle = u.Email,
                CreatedAt = u.CreatedAt
            }));

            return new DashboardResponse
            {
                TotalVehicles = totalVehicles,
                AvailableVehicles = availableVehicles,
                ActiveReservations = activeReservations,
                PickupsThisWeek = pickupsThisWeek,
                MonthRevenue = monthRevenue,
                Currency = Currency.Code,
                OpenReports = openReports,
                WeekDays = weekDays,
                AttentionItems = attention
                    .OrderByDescending(i => i.CreatedAt)
                    .Take(8)
                    .ToList()
            };
        }

        private static decimal ReservationRevenue(Reservation reservation)
        {
            if (reservation.Payment != null
                && reservation.Payment.Status == PaymentStatus.Completed)
            {
                return reservation.Payment.Amount;
            }

            if (reservation.Payment != null
                && reservation.Payment.Status == PaymentStatus.Refunded)
            {
                return 0;
            }

            return reservation.Status == ReservationStatus.Completed
                ? reservation.TotalPrice
                : 0;
        }

        private static DateTime StartOfWeek(DateTime date)
        {
            var diff = ((int)date.DayOfWeek + 6) % 7;
            return DateTime.SpecifyKind(date.AddDays(-diff), DateTimeKind.Utc);
        }
    }
}
