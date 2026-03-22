using Api.Dtos;

namespace Api.Application.Interfaces
{
    public interface IAuthService
    {
        Task Register(RegisterRequest request);
        Task<AuthResponse> Login(LoginRequest request);
    }
}