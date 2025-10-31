using Genasys.OrderProcessing.Application.Common.Interfaces;
using Genasys.OrderProcessing.Contracts.Requests;
using Genasys.OrderProcessing.Contracts.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Genasys.OrderProcessing.Infrastructure.Clients
{
    public class OrderProcessingClient : IOrderProcessingClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<OrderProcessingClient> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OrderProcessingClient(HttpClient httpClient, ILogger<OrderProcessingClient> logger, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;

            SetAuthHeader();
        }

        private void SetAuthHeader()
        {
            var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(token);
            }
            else
            {
                _logger.LogWarning("OrderProcessingClient: No Authorization header found in current HttpContext. Service-to-service calls may fail.");
            }
        }

        private async Task<bool> PostAsync(string url, HttpContent content)
        {
            try
            {
                var response = await _httpClient.PostAsync(url, content);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("HTTP POST to {Url} failed with status {StatusCode}. Response: {Error}", url, response.StatusCode, error);
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "HTTP POST to {Url} failed.", url);
                return false;
            }
        }

        public Task<bool> ReserveInventoryAsync(string productId, int quantity)
        {
            var request = new ReserveInventoryRequest { Quantity = quantity };
            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            return PostAsync($"api/inventory/{productId}/reserve", content);
        }

        public Task<bool> ReleaseInventoryAsync(string productId, int quantity)
        {
            var request = new ReserveInventoryRequest { Quantity = quantity };
            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            return PostAsync($"api/inventory/{productId}/release", content);
        }

        public async Task<ProcessPaymentResponse?> ProcessPaymentAsync(ProcessPaymentRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/payments/process", request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ProcessPaymentResponse>();
                }

                var error = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("HTTP POST to api/payments/process failed with status {StatusCode}. Response: {Error}", response.StatusCode, error);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "HTTP POST to api/payments/process failed.");
                return null;
            }
        }
    }
}
