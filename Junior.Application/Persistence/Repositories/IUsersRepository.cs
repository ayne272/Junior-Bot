using Junior.Domain.Models;

namespace Junior.Application.Persistence.Repositories;

public interface IUsersRepository
{
    Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<User?> GetByIdWithMembershipsAsync(long id, CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    void Update(User user);
}
