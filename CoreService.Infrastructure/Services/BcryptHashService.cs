using CoreService.Domain.Interfaces;

namespace CoreService.Infrastructure.Services;

public class BcryptHashService : IHashService
{
    public string Hash(string senha) => BCrypt.Net.BCrypt.HashPassword(senha);
    public bool Verify(string senha, string hash) => BCrypt.Net.BCrypt.Verify(senha, hash);
}