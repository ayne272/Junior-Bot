using Junior.Domain.Models;
using Junior.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Junior.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Chat> Chats => Set<Chat>();
    public DbSet<Member> ChatMembers => Set<Member>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new ChatConfiguration());
        modelBuilder.ApplyConfiguration(new MemberConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}
