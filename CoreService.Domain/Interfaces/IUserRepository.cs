using CoreService.Domain.Entities;

namespace CoreService.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> ObterPorEmailAsync(string email);
    Task<List<User>> ListarTodosAsync();
    Task AdicionarAsync(User user);
}