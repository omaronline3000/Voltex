using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Voltex.Core.DTOs;
using Voltex.Core.Sharing;

namespace Voltex.Infrastructure.Services
{
    public class PaymobClient
    {
        private readonly HttpClient _httpClient;
        private readonly PaymobSettings _settings;

        public PaymobClient(
            IHttpClientFactory httpClientFactory,
            IOptions<PaymobSettings> options)
        {
            _httpClient = httpClientFactory.CreateClient("Paymob");
            _settings = options.Value;
        }

        public async Task<PaymobIntentionResponse> CreateIntentionAsync(
            PaymobIntentionRequest request)
        {
            using var httpRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "v1/intention/");

            httpRequest.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Token",
                    _settings.SecretKey);

            httpRequest.Content = JsonContent.Create(request);

            using var response = await _httpClient.SendAsync(httpRequest);

            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Paymob API Error: {(int)response.StatusCode} - {responseContent}");
            }

            var result =
                System.Text.Json.JsonSerializer.Deserialize<PaymobIntentionResponse>(
                    responseContent,
                    new System.Text.Json.JsonSerializerOptions(
                        System.Text.Json.JsonSerializerDefaults.Web));

            return result ?? throw new InvalidOperationException(
                "Paymob returned an empty response.");
        }

        public string BuildCheckoutUrl(string clientSecret)
        {
            var baseurl = _settings.BaseUrl.TrimEnd("/");
            return $"{baseurl}/unifiedcheckout/" +
                   $"?publicKey={Uri.EscapeDataString(_settings.PublicKey)}" +
                   $"&clientSecret={Uri.EscapeDataString(clientSecret)}";
        }

    }

}
