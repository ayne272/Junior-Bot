using Junior.Application.Persistence.Repositories;
using Junior.Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Junior.Infrastructure.Persistence.Repositories;

public class CachingUsersRepository(
    IUsersRepository usersRepository,
    IMemoryCache memoryCache
    ) : IUsersRepository
{
    private readonly IUsersRepository decorated = usersRepository;
    private readonly IMemoryCache memoryCache = memoryCache;
    private static readonly TimeSpan CacheTime = TimeSpan.FromMinutes(10);

    public Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        string cacheKey = $"user-{user.Id}";
        memoryCache.Set(cacheKey, user, CacheTime);

        return decorated.AddAsync(user, cancellationToken);
    }

    public async Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        string cacheKey = $"user-{id}";

        return await memoryCache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheTime);

            return await decorated.GetByIdAsync(id, cancellationToken);
        });
    }

    public async Task<User?> GetByIdWithMembershipsAsync(long id, CancellationToken cancellationToken = default)
    {
        string cacheKey = $"user-{id}";

        return await memoryCache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheTime);

            return await decorated.GetByIdWithMembershipsAsync(id, cancellationToken);
        });
    }

    public void Update(User user)
    {
        string cacheKey = $"user-{user.Id}";
        memoryCache.Remove(cacheKey);

        decorated.Update(user);
    }
}

