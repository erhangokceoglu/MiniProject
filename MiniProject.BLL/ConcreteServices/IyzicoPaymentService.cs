using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using MiniProject.BLL.AbstractServices;
namespace MiniProject.BLL.ConcreteServices;

public class IyzicoPaymentService : IIyzicoPaymentService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _configuration;

    public IyzicoPaymentService(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        _configuration = configuration;
    }

    public async Task<bool> ProcessPaymentAsync(Guid userId, Guid courseId, decimal amount, string paymentMethodNonce, CancellationToken cancellationToken = default)
    {
        // Build request payload — adjust fields to match iyzico API exactly
        var payload = new
        {
            locale = "tr",
            conversationId = Guid.NewGuid().ToString(),
            price = amount.ToString("F2", CultureInfo.InvariantCulture),
            paidPrice = amount.ToString("F2", CultureInfo.InvariantCulture),
            currency = _configuration["IyzicoSettings:Currency"] ?? "TRY",
            // Using paymentMethodNonce as token/card reference in this example.
            paymentCard = new
            {
                cardToken = paymentMethodNonce
            },
            buyer = new
            {
                id = userId.ToString(),
                name = "buyer",
                surname = "buyer",
                email = "buyer@example.com"
            },
            // callbackUrl is optional for server-side flow
            callbackUrl = _configuration["IyzicoSettings:CallbackUrl"] ?? "https://example.com/callback"
        };

        // Add authentication headers expected by your iyzico account
        var apiKey = _configuration["IyzicoSettings:ApiKey"] ?? string.Empty;
        var secretKey = _configuration["IyzicoSettings:SecretKey"] ?? string.Empty;
        if (!string.IsNullOrEmpty(apiKey))
        {
            // Set headers as required by iyzico; update according to real spec
            if (!_http.DefaultRequestHeaders.Contains("x-iyzico-apiKey"))
                _http.DefaultRequestHeaders.Add("x-iyzico-apiKey", apiKey);

            if (!_http.DefaultRequestHeaders.Contains("x-iyzico-secret"))
                _http.DefaultRequestHeaders.Add("x-iyzico-secret", secretKey);
        }

        // Endpoint configured in appsettings (e.g. "/payment/auth" for sandbox)
        var endpoint = _configuration["IyzicoSettings:PaymentEndpoint"] ?? "/payment/auth";

        var resp = await _http.PostAsJsonAsync(endpoint, payload, cancellationToken);

        if (!resp.IsSuccessStatusCode)
        {
            // Log/inspect resp.Content if needed
            return false;
        }

        // Read response and try to detect success. Adjust to real response schema.
        var content = await resp.Content.ReadAsStringAsync(cancellationToken);
        try
        {
            using var doc = JsonDocument.Parse(content);
            if (doc.RootElement.TryGetProperty("status", out var statusElement))
            {
                var status = "success";
                return string.Equals(status, "success", StringComparison.OrdinalIgnoreCase)
                       || string.Equals(status, "SUCCESS", StringComparison.OrdinalIgnoreCase);
            }

            // Alternatively check a boolean or resultCode field depending on API
            if (doc.RootElement.TryGetProperty("statusCode", out var codeElem))
            {
                // example: check for a 1000-ish success code (adjust to provider)
                if (codeElem.ValueKind == JsonValueKind.Number && codeElem.GetInt32() == 1000)
                    return true;
            }
        }
        catch
        {
            // ignore parse errors
        }

        return false;
    }
}