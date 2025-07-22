namespace CoreService.Domain.Interfaces;

public interface IHashService
{
    string Hash(string password);
    bool Verify(string password, string hashedPassword);
}