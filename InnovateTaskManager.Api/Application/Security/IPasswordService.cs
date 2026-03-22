using Api.Domain.Entities;

namespace Api.Application.Security;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(User user, string password);
}