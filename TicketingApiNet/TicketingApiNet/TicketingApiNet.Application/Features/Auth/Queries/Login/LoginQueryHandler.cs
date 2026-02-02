using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TicketingApiNet.Application.DTOs.Auth;
using TicketingApiNet.Application.DTOs.User;
using TicketingApiNet.Application.Interfaces;

namespace TicketingApiNet.Application.Features.Auth.Queries.Login;

public class LoginQueryHandler : IRequestHandler<LoginQuery, AuthenticationResultDTO>
{
    private readonly IAuthService _authService;

    public LoginQueryHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<AuthenticationResultDTO> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        return await _authService.LoginAsync(new LoginDTO { Email = request.Email, Password = request.Password });
    }
}
