using Junior.Application.Interfaces;

namespace Junior.Infrastructure.Persistence;

public class Database(ApplicationDbContext dbContext) : IDatabase
{
    private readonly ApplicationDbContext dbContext = dbContext;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}