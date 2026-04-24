namespace Client.Application.Interfaces;

public interface IAuthClient
{
    Task LoginAsync(string email, string password, CancellationToken cancellationToken = default);
}