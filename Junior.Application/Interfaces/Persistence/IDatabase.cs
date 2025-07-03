namespace Junior.Application.Interfaces;

public interface IDatabase
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
