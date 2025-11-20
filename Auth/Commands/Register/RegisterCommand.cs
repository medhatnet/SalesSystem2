using MediatR;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalesSystem.Application.Features.Auth.Commands.Register
{
    public class RegisterCommand : IRequest<int>
    {
        [Required]
        [StringLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string FullName { get; set; } = string.Empty;

        public List<int> RoleIds { get; set; } = new List<int>();
    }
}