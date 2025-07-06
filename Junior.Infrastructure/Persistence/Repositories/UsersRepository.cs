using Junior.Application.Persistence.Repositories;
using Junior.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Junior.Infrastructure.Persistence.Repositories;

public class UsersRepository(ApplicationDbContext dbContext) : IUsersRepository
{
    private readonly ApplicationDbContext dbContext = dbContext;

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await dbContext.Users.AddAsync(user, cancellationToken);
    }

    public async Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetByIdWithMembershipsAsync(long id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .Include(u => u.ChatMemberships)
            .ThenInclude(m => m.Chat)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public void Update(User user)
    {
        dbContext.Users.Update(user);
    }
}

