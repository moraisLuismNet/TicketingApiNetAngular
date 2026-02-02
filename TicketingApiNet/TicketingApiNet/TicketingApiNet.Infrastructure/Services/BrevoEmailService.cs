using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Infrastructure.Services
{
    public class BrevoEmailService : IEmailService
    {
        private readonly ILogger<BrevoEmailService> _logger;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public BrevoEmailService(ILogger<BrevoEmailService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            _httpClient = new HttpClient();
        }

        public async Task<(bool Success, string? ErrorMessage)> SendEmailAsync(string to, string subject, string body)
        {
            var apiKey = GetBrevoApiKey();
            var fromEmail = _configuration["EmailConfiguration:FromEmail"];
            var fromName = _configuration["EmailConfiguration:FromName"];

            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("Brevo API Key is missing. Email not sent.");
                return (false, "Brevo API Key is missing.");
            }

            _logger.LogInformation("Sending email to {To} with subject '{Subject}'", to, subject);

            var requestBody = new
            {
                sender = new { name = fromName, email = fromEmail },
                to = new[] { new { email = to } },
                subject = subject,
                htmlContent = body
            };

            var result = await SendBrevoRequestAsync(requestBody, apiKey);
            _logger.LogInformation("Email sending result for {To}: Success={Success}, Error={Error}", to, result.Success, result.ErrorMessage);
            return result;
        }

        public async Task<(bool Success, string? ErrorMessage)> SendTemplateEmailAsync<T>(string to, string templateId, T model)
        {
            var apiKey = GetBrevoApiKey();
            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("Brevo API Key is missing. Template email not sent.");
                return (false, "Brevo API Key is missing.");
            }

            var requestBody = new
            {
                to = new[] { new { email = to } },
                templateId = int.Parse(templateId),
                paramsContent = model
            };

            return await SendBrevoRequestAsync(requestBody, apiKey);
        }

        private string? GetBrevoApiKey()
        {
            _logger.LogInformation("Attempting to retrieve Brevo API Key...");

            // Try from IConfiguration
            var apiKey = _configuration["EmailConfiguration:BrevoApiKey"];
            if (!string.IsNullOrEmpty(apiKey) && apiKey != "${BREVO_API_KEY}")
            {
                _logger.LogInformation("Found Brevo API Key in Configuration (appsettings). Key starts with: {0}", MaskKey(apiKey));
                return apiKey;
            }

            _logger.LogInformation("Brevo API Key not found in appsettings or is placeholder. Checking environment variables...");

            // Try from Environment Variables
            apiKey = Environment.GetEnvironmentVariable("BREVO_API_KEY");
            if (!string.IsNullOrEmpty(apiKey))
            {
                _logger.LogInformation("Found Brevo API Key in Environment Variable 'BREVO_API_KEY'. Key starts with: {0}", MaskKey(apiKey));
                return apiKey;
            }

            // Diagnostic: List all environment variables that might be related
            _logger.LogWarning("BREVO_API_KEY not found in environment. Scanning for similar environment variables...");
            foreach (System.Collections.DictionaryEntry de in Environment.GetEnvironmentVariables())
            {
                string key = de.Key.ToString()!;
                if (key.Contains("BREVO", StringComparison.OrdinalIgnoreCase) || key.Contains("API_KEY", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogInformation("Found potential variable: {0}", key);
                }
            }

            return null;
        }

        private string MaskKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return "EMPTY";
            if (key.Length <= 5) return "***";
            return key.Substring(0, 5) + "...";
        }

        private async Task<(bool Success, string? ErrorMessage)> SendBrevoRequestAsync(object body, string apiKey)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.brevo.com/v3/smtp/email");
                request.Headers.Add("api-key", apiKey);
                request.Content = JsonContent.Create(body);

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Email sent successfully via Brevo.");
                    return (true, null);
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Failed to send email via Brevo. Status: {response.StatusCode}, Error: {error}");
                    return (false, $"Brevo API Error: {response.StatusCode} - {error}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while sending email via Brevo.");
                return (false, $"Internal Error: {ex.Message}");
            }
        }
    }
}

