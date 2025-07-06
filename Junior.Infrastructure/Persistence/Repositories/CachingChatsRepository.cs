using Junior.Application.Persistence.Repositories;
using Junior.Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Junior.Infrastructure.Persistence.Repositories;

public class CachingChatsRepository(
    IChatsRepository chatsRepository,
    IMemoryCache memoryCache
    ) : IChatsRepository
{
    private readonly IChatsRepository decorated = chatsRepository;
    private readonly IMemoryCache memoryCache = memoryCache;
    private static readonly TimeSpan CacheTime = TimeSpan.FromMinutes(10);

    public Task AddAsync(Chat chat, CancellationToken cancellationToken = default)
    {
        string cacheKey = $"chat-{chat.Id}";
        memoryCache.Set(cacheKey, chat, CacheTime);

        return decorated.AddAsync(chat, cancellationToken);
    }

    public async Task<Chat?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        string cacheKey = $"chat-{id}";

        return await memoryCache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheTime);

            return await decorated.GetByIdAsync(id, cancellationToken);
        });
    }

    public async Task<Chat?> GetByIdWithMembersAsync(long id, CancellationToken cancellationToken = default)
    {
        string cacheKey = $"chat-{id}";

        return await memoryCache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheTime);

            return await decorated.GetByIdWithMembersAsync(id, cancellationToken);
        });
    }

    public void Update(Chat chat)
    {
        string cacheKey = $"chat-{chat.Id}";
        memoryCache.Remove(cacheKey);

        decorated.Update(chat);
    }
}