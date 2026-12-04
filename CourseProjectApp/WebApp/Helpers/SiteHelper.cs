using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using WebApp.DatabaseLibrary.Models;

namespace WebApp.Helpers
{
    public static class SiteHelper
    {
        public static async Task<string> GetErrorAsync(HttpResponseMessage response, string fallbackError)
        {
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("message", out var msg))
                    return msg.GetString() ?? fallbackError;
            }
            catch
            {
                Console.WriteLine($"ERROR: {fallbackError}");
            }
            return fallbackError;
        }

        public static HttpClient GetApiClient(IHttpClientFactory httpClientFactory, ClaimsPrincipal user)
        {
            var client = httpClientFactory.CreateClient("TracksApi");
            string? token = user.FindFirst("AccessToken")?.Value;
            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }
    }
}
