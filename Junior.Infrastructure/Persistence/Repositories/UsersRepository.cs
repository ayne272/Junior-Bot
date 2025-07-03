using Junior.Application.Interfaces;
using Junior.Domain.Models;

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
        return await dbContext.Users.FindAsync(id, cancellationToken);
    }
}

