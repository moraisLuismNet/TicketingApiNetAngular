using System.ComponentModel.DataAnnotations;

namespace TicketingApiNet.Application.DTOs.User;

public class UpdateUserDTO
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public void UpdateEntity(TicketingApiNet.Domain.Entities.User user)
    {
        if (user == null) return;
        user.FullName = FullName;
        user.Email = Email;
    }
}
