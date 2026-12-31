using AutoRent.Model;
using AutoRent.Model.Exceptions;
using AutoRent.Model.Responses;
using AutoRent.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly AutoRentDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _userAccessor;
        private readonly IPayPalGateway _payPalGateway;
        private readonly INotificationDispatcher _notificationDispatcher;

        public PaymentService(
            AutoRentDbContext dbContext,
            IAuthenticatedUserAccessor userAccessor,
            IPayPalGateway payPalGateway,
            INotificationDispatcher notificationDispatcher)
        {
            _dbContext = dbContext;
            _userAccessor = userAccessor;
            _payPalGateway = payPalGateway;
            _notificationDispatcher = notificationDispatcher;
        }

        public async Task<PaymentCreateResponse> CreateAsync(int reservationId)
        {
            var userId = RequireUserId();
            var reservation = await _dbContext.Reservations
                .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (reservation == null || reservation.UserId != userId)
            {
                throw new KeyNotFoundException($"Reservation with id {reservationId} not found.");
            }

            if (reservation.Status != ReservationStatus.Confirmed)
            {
                throw new ClinetException("Only a confirmed reservation can be paid.");
            }

            var payment = await _dbContext.Payments
                .FirstOrDefaultAsync(p => p.ReservationId == reservationId);

            if (payment?.Status == PaymentStatus.Completed)
            {
                throw new ClinetException("This reservation is already paid.");
            }

            if (payment?.Status == PaymentStatus.Refunded)
            {
                throw new ClinetException("This reservation payment was already refunded.");
            }

            if (payment != null
                && payment.Status == PaymentStatus.Created
                && !string.IsNullOrWhiteSpace(payment.PayPalOrderId))
            {
                var existingOrder = await _payPalGateway.GetOrderAsync(payment.PayPalOrderId);
                if (!string.IsNullOrWhiteSpace(existingOrder.ApproveUrl)
                    && !string.Equals(existingOrder.Status, "COMPLETED", StringComparison.OrdinalIgnoreCase))
                {
                    return new PaymentCreateResponse
                    {
                        ReservationId = reservation.Id,
                        OrderId = payment.PayPalOrderId,
                        ApproveUrl = existingOrder.ApproveUrl,
                        Amount = payment.Amount,
                        Currency = payment.Currency,
                        Status = payment.Status.ToString()
                    };
                }
            }

            var order = await _payPalGateway.CreateOrderAsync(reservation.TotalPrice, Currency.Code);
            if (string.IsNullOrWhiteSpace(order.ApproveUrl))
            {
                throw new ClinetException("PayPal did not return an approval link.");
            }

            if (payment == null)
            {
                payment = new Payment
                {
                    ReservationId = reservation.Id,
                    CreatedAt = DateTime.UtcNow
                };
                _dbContext.Payments.Add(payment);
            }

            payment.Amount = reservation.TotalPrice;
            payment.Currency = Currency.Code;
            payment.Status = PaymentStatus.Created;
            payment.PayPalOrderId = order.OrderId;
            payment.PayPalCaptureId = null;
            payment.PaidAt = null;
            await _dbContext.SaveChangesAsync();

            return new PaymentCreateResponse
            {
                ReservationId = reservation.Id,
                OrderId = order.OrderId,
                ApproveUrl = order.ApproveUrl,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status.ToString()
            };
        }

        public async Task<PaymentResponse> ConfirmAsync(string orderId)
        {
            var userId = RequireUserId();
            if (string.IsNullOrWhiteSpace(orderId))
            {
                throw new ClinetException("PayPal order id is required.");
            }

            var payment = await _dbContext.Payments
                .Include(p => p.Reservation)
                .FirstOrDefaultAsync(p => p.PayPalOrderId == orderId);

            if (payment == null || payment.Reservation.UserId != userId)
            {
                throw new KeyNotFoundException("Payment was not found.");
            }

            if (payment.Status == PaymentStatus.Completed)
            {
                return Map(payment);
            }

            if (payment.Status == PaymentStatus.Refunded)
            {
                throw new ClinetException("This reservation payment was already refunded.");
            }

            if (payment.Reservation.Status != ReservationStatus.Confirmed)
            {
                throw new ClinetException("Only a confirmed reservation can be paid.");
            }

            var capture = await _payPalGateway.CaptureOrderAsync(orderId);
            if (!string.Equals(capture.Status, "COMPLETED", StringComparison.OrdinalIgnoreCase))
            {
                throw new ClinetException("PayPal payment is not completed.");
            }

            if (capture.Amount != payment.Amount
                || !string.Equals(capture.Currency, payment.Currency, StringComparison.OrdinalIgnoreCase))
            {
                throw new ClinetException("PayPal payment amount does not match the reservation total.");
            }

            payment.Status = PaymentStatus.Completed;
            payment.PayPalCaptureId = capture.CaptureId;
            payment.PaidAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            await _notificationDispatcher.SendAsync(
                payment.Reservation.UserId,
                "Payment received",
                $"Payment of {payment.Amount:0.00} {payment.Currency} for reservation #{payment.ReservationId} was completed.",
                "Paid");

            return Map(payment);
        }

        public async Task RefundIfPaidAsync(int reservationId)
        {
            var payment = await _dbContext.Payments
                .FirstOrDefaultAsync(p => p.ReservationId == reservationId);

            if (payment == null || payment.Status != PaymentStatus.Completed)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(payment.PayPalCaptureId))
            {
                throw new ClinetException("Paid reservation does not have a PayPal capture.");
            }

            await _payPalGateway.RefundCaptureAsync(
                payment.PayPalCaptureId,
                payment.Amount,
                payment.Currency);

            payment.Status = PaymentStatus.Refunded;
            payment.RefundAmount = payment.Amount;
            payment.RefundedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            var reservation = await _dbContext.Reservations
                .AsNoTracking()
                .FirstAsync(r => r.Id == reservationId);
            await _notificationDispatcher.SendAsync(
                reservation.UserId,
                "Payment refunded",
                $"Refund of {payment.Amount:0.00} {payment.Currency} for reservation #{reservation.Id} was completed.",
                "Refunded");
        }

        private int RequireUserId()
        {
            var userId = _userAccessor.GetUserId();
            if (!userId.HasValue)
            {
                throw new ClinetException("User is not authenticated.");
            }

            return userId.Value;
        }

        private static PaymentResponse Map(Payment payment)
        {
            return new PaymentResponse
            {
                Id = payment.Id,
                ReservationId = payment.ReservationId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status.ToString(),
                IsPaid = payment.Status == PaymentStatus.Completed,
                PaidAt = payment.PaidAt,
                RefundedAt = payment.RefundedAt,
                RefundAmount = payment.RefundAmount
            };
        }
    }
}
