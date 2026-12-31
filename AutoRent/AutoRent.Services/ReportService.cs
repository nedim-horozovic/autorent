using AutoRent.Model;
using AutoRent.Model.Exceptions;
using AutoRent.Model.Responses;
using AutoRent.Services.Database;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AutoRent.Services
{
    public class ReportService : IReportService
    {
        private readonly AutoRentDbContext _dbContext;

        public ReportService(AutoRentDbContext dbContext)
        {
            _dbContext = dbContext;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<RevenueReportResponse> GetRevenueAsync(int year, int month)
        {
            ValidateMonth(year, month);
            var monthStart = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var monthEnd = monthStart.AddMonths(1);
            var weeks = BuildWeeks(year, month);

            var entries = await LoadRevenueEntriesAsync(monthStart, monthEnd);

            foreach (var week in weeks)
            {
                var weekEndExclusive = week.EndDate.AddDays(1);
                week.Revenue = entries
                    .Where(e => e.Date >= week.StartDate && e.Date < weekEndExclusive)
                    .Sum(e => e.Amount);
            }

            return new RevenueReportResponse
            {
                Year = year,
                Month = month,
                Currency = Currency.Code,
                TotalRevenue = weeks.Sum(w => w.Revenue),
                Weeks = weeks
            };
        }

        public async Task<TopVehicleReportResponse> GetTopVehiclesAsync(int year, int month)
        {
            ValidateMonth(year, month);
            var monthStart = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var monthEnd = monthStart.AddMonths(1);

            var reservations = await _dbContext.Reservations
                .AsNoTracking()
                .Include(r => r.Vehicle)
                .Include(r => r.Payment)
                .Where(r =>
                    r.Status != ReservationStatus.Cancelled
                    && r.StartAt >= monthStart
                    && r.StartAt < monthEnd)
                .ToListAsync();

            var items = reservations
                .GroupBy(r => new { r.VehicleId, r.Vehicle.Name })
                .Select(g => new TopVehicleItemResponse
                {
                    VehicleId = g.Key.VehicleId,
                    VehicleName = g.Key.Name,
                    ReservationCount = g.Count(),
                    Revenue = g.Sum(ReservationRevenue)
                })
                .OrderByDescending(i => i.ReservationCount)
                .ThenByDescending(i => i.Revenue)
                .ThenBy(i => i.VehicleName)
                .ToList();

            return new TopVehicleReportResponse
            {
                Year = year,
                Month = month,
                Currency = Currency.Code,
                Items = items
            };
        }

        public async Task<byte[]> GetRevenuePdfAsync(int year, int month)
        {
            var report = await GetRevenueAsync(year, month);
            var monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(36);
                    page.Header().Text($"Revenue report · {monthName}").FontSize(18).Bold();
                    page.Content().PaddingTop(16).Column(column =>
                    {
                        column.Item().Text($"Total revenue: {report.TotalRevenue:0.00} {report.Currency}");
                        column.Item().PaddingTop(12).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });
                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(6).Text("Week").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(6).Text("Period").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(6).Text("Revenue").Bold();
                            });
                            foreach (var week in report.Weeks)
                            {
                                table.Cell().Padding(6).Text(week.Label);
                                table.Cell().Padding(6).Text($"{week.StartDate:dd.MM.yyyy} - {week.EndDate:dd.MM.yyyy}");
                                table.Cell().Padding(6).Text($"{week.Revenue:0.00} {report.Currency}");
                            }
                        });
                    });
                    page.Footer().AlignRight().Text(text =>
                    {
                        text.Span("AutoRent  ");
                        text.CurrentPageNumber();
                    });
                });
            }).GeneratePdf();
        }

        public async Task<byte[]> GetTopVehiclesPdfAsync(int year, int month)
        {
            var report = await GetTopVehiclesAsync(year, month);
            var monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(36);
                    page.Header().Text($"Top vehicles · {monthName}").FontSize(18).Bold();
                    page.Content().PaddingTop(16).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });
                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(6).Text("Vehicle").Bold();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(6).Text("Reservations").Bold();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(6).Text("Revenue").Bold();
                        });
                        if (report.Items.Count == 0)
                        {
                            table.Cell().ColumnSpan(3).Padding(6).Text("No reservations in this month.");
                        }
                        else
                        {
                            foreach (var item in report.Items)
                            {
                                table.Cell().Padding(6).Text(item.VehicleName);
                                table.Cell().Padding(6).Text(item.ReservationCount.ToString());
                                table.Cell().Padding(6).Text($"{item.Revenue:0.00} {report.Currency}");
                            }
                        }
                    });
                    page.Footer().AlignRight().Text(text =>
                    {
                        text.Span("AutoRent  ");
                        text.CurrentPageNumber();
                    });
                });
            }).GeneratePdf();
        }

        private async Task<List<(DateTime Date, decimal Amount)>> LoadRevenueEntriesAsync(
            DateTime monthStart,
            DateTime monthEnd)
        {
            var reservations = await _dbContext.Reservations
                .AsNoTracking()
                .Include(r => r.Payment)
                .Where(r => r.Status != ReservationStatus.Cancelled)
                .ToListAsync();

            var entries = new List<(DateTime Date, decimal Amount)>();
            foreach (var reservation in reservations)
            {
                var amount = ReservationRevenue(reservation);
                if (amount <= 0)
                {
                    continue;
                }

                var date = reservation.Payment?.Status == PaymentStatus.Completed
                    && reservation.Payment.PaidAt.HasValue
                    ? reservation.Payment.PaidAt.Value
                    : reservation.StartAt;
                if (date >= monthStart && date < monthEnd)
                {
                    entries.Add((date, amount));
                }
            }

            return entries;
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

        private static List<RevenueWeekResponse> BuildWeeks(int year, int month)
        {
            var lastDay = DateTime.DaysInMonth(year, month);
            var ranges = new[]
            {
                (1, Math.Min(7, lastDay)),
                (8, Math.Min(14, lastDay)),
                (15, Math.Min(21, lastDay)),
                (22, lastDay)
            };

            var weeks = new List<RevenueWeekResponse>();
            for (var index = 0; index < ranges.Length; index++)
            {
                var start = ranges[index].Item1;
                var end = ranges[index].Item2;
                if (start > lastDay)
                {
                    continue;
                }

                weeks.Add(new RevenueWeekResponse
                {
                    Label = $"W{index + 1}",
                    StartDate = new DateTime(year, month, start, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(year, month, end, 0, 0, 0, DateTimeKind.Utc)
                });
            }

            return weeks;
        }

        private static void ValidateMonth(int year, int month)
        {
            if (year < 2000 || year > 2100 || month < 1 || month > 12)
            {
                throw new ClinetException("Year and month are not valid.");
            }
        }
    }
}
