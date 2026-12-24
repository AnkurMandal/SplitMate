using Microsoft.EntityFrameworkCore;
using SplitMate.Api.Data;
using SplitMate.Api.Entities;

namespace SplitMate.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
}

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(int id) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == id);
}
