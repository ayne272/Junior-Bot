using Junior.Application.Interfaces;
using Junior.Domain.Models;

namespace Junior.Infrastructure.Persistence.Repositories;

public class ChatsRepository(ApplicationDbContext dbContext) : IChatsRepository
{
    private readonly ApplicationDbContext dbContext = dbContext;

    public async Task AddAsync(Chat chat, CancellationToken cancellationToken = default)
    {
        await dbContext.Chats.AddAsync(chat,cancellationToken);
    }

    public async Task<Chat?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Chats.FindAsync(id,cancellationToken);
    }
}

