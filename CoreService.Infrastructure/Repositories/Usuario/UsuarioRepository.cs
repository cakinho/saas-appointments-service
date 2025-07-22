using CoreService.Domain.Interfaces;
using CoreService.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Infrastructure.Repositories.Usuario;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Domain.Entities.User?> ObterPorEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<List<Domain.Entities.User>> ListarTodosAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task AdicionarAsync(Domain.Entities.User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
}