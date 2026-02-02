using System.ComponentModel.DataAnnotations;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Application.DTOs.Auth
{
    public class LoginDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterDTO
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        public TicketingApiNet.Domain.Entities.User ToEntity()
        {
            return new TicketingApiNet.Domain.Entities.User
            {
                Username = Username,
                Email = Email,
                FullName = FullName,
                PasswordHash = string.Empty // Will be hashed in service
            };
        }
    }
}

namespace TicketingApiNet.Application.DTOs.User
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public System.DateTime CreatedAt { get; set; }

        public static UserDTO FromEntity(TicketingApiNet.Domain.Entities.User user)
        {
            if (user == null) return null!;

            return new UserDTO
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }
    }

}
