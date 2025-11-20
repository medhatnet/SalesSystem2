using MediatR;
using SalesSystem.Application.Features.Auth.DTOs;

namespace SalesSystem.Application.Features.Auth.Commands.Login
{
    public class LoginCommand : IRequest<LoginResponse>
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string IpAddress { get; internal set; }
    }
}