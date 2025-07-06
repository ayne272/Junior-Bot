using Junior.Application.Persistence.Repositories;
using Junior.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Junior.Infrastructure.Persistence.Repositories;

public class ChatsRepository(ApplicationDbContext dbContext) : IChatsRepository
{
    private readonly ApplicationDbContext dbContext = dbContext;

    public async Task AddAsync(Chat chat, CancellationToken cancellationToken = default)
    {
        await dbContext.Chats.AddAsync(chat, cancellationToken);
    }

    public async Task<Chat?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Chats
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Chat?> GetByIdWithMembersAsync(long id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Chats
            .AsNoTracking()
            .Include(c => c.Members)
            .ThenInclude(m => m.User)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public void UpdateAsync(Chat chat)
    {
        dbContext.Chats.Update(chat);
    }
}
