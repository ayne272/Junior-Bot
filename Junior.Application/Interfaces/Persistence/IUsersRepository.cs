using Junior.Domain.Models;

namespace Junior.Application.Interfaces;

public interface IUsersRepository
{
    Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<User?> GetByIdWithMembershipsAsync(long id, CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
}
