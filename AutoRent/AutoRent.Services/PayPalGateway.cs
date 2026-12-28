using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AutoRent.Model.Exceptions;

namespace AutoRent.Services
{
    public class PayPalGateway : IPayPalGateway
    {
        private readonly HttpClient _httpClient;

        public PayPalGateway(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PayPalOrderResult> CreateOrderAsync(decimal amount, string currency)
        {
            var token = await GetAccessTokenAsync();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}/v2/checkout/orders");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Content = new StringContent(
                JsonSerializer.Serialize(new
                {
                    intent = "CAPTURE",
                    purchase_units = new[]
                    {
                        new
                        {
                            amount = new
                            {
                                currency_code = currency,
                                value = amount.ToString("0.00", CultureInfo.InvariantCulture)
                            }
                        }
                    },
                    application_context = new
                    {
                        brand_name = "AutoRent",
                        user_action = "PAY_NOW",
                        return_url = "https://example.com/paypal/return",
                        cancel_url = "https://example.com/paypal/cancel"
                    }
                }),
                Encoding.UTF8,
                "application/json");

            using var response = await _httpClient.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new ClinetException("PayPal order could not be created.");
            }

            return ParseOrder(body);
        }

        public async Task<PayPalCaptureResult> CaptureOrderAsync(string orderId)
        {
            var token = await GetAccessTokenAsync();
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{BaseUrl}/v2/checkout/orders/{orderId}/capture");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                var existing = await GetOrderAsync(orderId);
                if (string.Equals(existing.Status, "COMPLETED", StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrWhiteSpace(existing.CaptureId)
                    && existing.Amount.HasValue
                    && !string.IsNullOrWhiteSpace(existing.Currency))
                {
                    return new PayPalCaptureResult
                    {
                        OrderId = existing.OrderId,
                        Status = existing.Status,
                        CaptureId = existing.CaptureId,
                        Amount = existing.Amount.Value,
                        Currency = existing.Currency
                    };
                }

                throw new ClinetException("PayPal payment could not be confirmed.");
            }

            var captured = ParseOrder(body);
            if (string.IsNullOrWhiteSpace(captured.CaptureId)
                || !captured.Amount.HasValue
                || string.IsNullOrWhiteSpace(captured.Currency))
            {
                throw new ClinetException("PayPal capture did not return a payment amount.");
            }

            return new PayPalCaptureResult
            {
                OrderId = captured.OrderId,
                Status = captured.Status,
                CaptureId = captured.CaptureId,
                Amount = captured.Amount.Value,
                Currency = captured.Currency
            };
        }

        public async Task<PayPalOrderResult> GetOrderAsync(string orderId)
        {
            var token = await GetAccessTokenAsync();
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{BaseUrl}/v2/checkout/orders/{orderId}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var response = await _httpClient.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new ClinetException("PayPal order could not be loaded.");
            }

            return ParseOrder(body);
        }

        public async Task RefundCaptureAsync(string captureId, decimal amount, string currency)
        {
            var token = await GetAccessTokenAsync();
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{BaseUrl}/v2/payments/captures/{captureId}/refund");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Content = new StringContent(
                JsonSerializer.Serialize(new
                {
                    amount = new
                    {
                        currency_code = currency,
                        value = amount.ToString("0.00", CultureInfo.InvariantCulture)
                    }
                }),
                Encoding.UTF8,
                "application/json");

            using var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                throw new ClinetException("PayPal refund could not be completed.");
            }
        }

        private async Task<string> GetAccessTokenAsync()
        {
            var clientId = Environment.GetEnvironmentVariable("PAYPAL_CLIENT_ID");
            var clientSecret = Environment.GetEnvironmentVariable("PAYPAL_CLIENT_SECRET");
            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            {
                throw new ClinetException("PayPal is not configured.");
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}/v1/oauth2/token");
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
            request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials"
            });

            using var response = await _httpClient.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new ClinetException("PayPal authentication failed.");
            }

            using var document = JsonDocument.Parse(body);
            var token = document.RootElement.GetProperty("access_token").GetString();
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ClinetException("PayPal authentication failed.");
            }

            return token;
        }

        private static PayPalOrderResult ParseOrder(string body)
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            var result = new PayPalOrderResult
            {
                OrderId = root.GetProperty("id").GetString() ?? string.Empty,
                Status = root.GetProperty("status").GetString() ?? string.Empty
            };

            if (root.TryGetProperty("links", out var links))
            {
                foreach (var link in links.EnumerateArray())
                {
                    var rel = link.GetProperty("rel").GetString();
                    if (rel == "approve" || rel == "payer-action")
                    {
                        result.ApproveUrl = link.GetProperty("href").GetString();
                    }
                }
            }

            if (root.TryGetProperty("purchase_units", out var units) && units.GetArrayLength() > 0)
            {
                var unit = units[0];
                if (unit.TryGetProperty("payments", out var payments)
                    && payments.TryGetProperty("captures", out var captures)
                    && captures.GetArrayLength() > 0)
                {
                    var capture = captures[0];
                    result.CaptureId = capture.GetProperty("id").GetString();
                    if (capture.TryGetProperty("amount", out var captureAmount))
                    {
                        result.Amount = decimal.Parse(
                            captureAmount.GetProperty("value").GetString() ?? "0",
                            CultureInfo.InvariantCulture);
                        result.Currency = captureAmount.GetProperty("currency_code").GetString();
                    }
                }
                else if (unit.TryGetProperty("amount", out var amount))
                {
                    result.Amount = decimal.Parse(
                        amount.GetProperty("value").GetString() ?? "0",
                        CultureInfo.InvariantCulture);
                    result.Currency = amount.GetProperty("currency_code").GetString();
                }
            }

            return result;
        }

        private static string BaseUrl
        {
            get
            {
                var mode = Environment.GetEnvironmentVariable("PAYPAL_MODE");
                return string.Equals(mode, "live", StringComparison.OrdinalIgnoreCase)
                    ? "https://api-m.paypal.com"
                    : "https://api-m.sandbox.paypal.com";
            }
        }
    }
}
