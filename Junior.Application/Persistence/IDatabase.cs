namespace Junior.Application.Persistence;

public interface IDatabase
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
