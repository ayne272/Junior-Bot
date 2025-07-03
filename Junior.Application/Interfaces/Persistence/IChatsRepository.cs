using Junior.Domain.Models;

namespace Junior.Application.Interfaces;

public interface IChatsRepository
{
    Task<Chat?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<Chat?> GetByIdWithMembersAsync(long id, CancellationToken cancellationToken = default);
    Task AddAsync(Chat chat, CancellationToken cancellationToken = default);
}