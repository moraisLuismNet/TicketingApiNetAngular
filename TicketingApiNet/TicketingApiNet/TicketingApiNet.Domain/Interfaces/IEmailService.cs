using System.Threading.Tasks;

namespace TicketingApiNet.Domain.Interfaces
{
    public interface IEmailService
    {
        Task<(bool Success, string? ErrorMessage)> SendEmailAsync(string to, string subject, string body);
        Task<(bool Success, string? ErrorMessage)> SendTemplateEmailAsync<T>(string to, string templateId, T model);
    }
}
