using Backend.Application.Models.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Contracts
{
    public interface IAuthService
    {
        Task<AuthResponse> Login(AuthRequest request);
        Task<AuthResponse> RefreshToken(TokenRequest request);
        Task<AuthResponse> SignIn(RegistrationRequest request);
        (string, Guid)? ValidateToken(string token);
    }
}
