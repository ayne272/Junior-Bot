using Junior.Application.Persistence;

namespace Junior.Infrastructure.Persistence;

public class Database(ApplicationDbContext dbContext) : IDatabase
{
    private readonly ApplicationDbContext dbContext = dbContext;

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.SaveChangesAsync(cancellationToken);
    }
}