using Junior.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Junior.Infrastructure.Persistence.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.HasKey(cm => new { cm.ChatId, cm.UserId });

        builder.OwnsOne(cm => cm.Penis, penisBuilder =>
        {
            penisBuilder.Property(p => p.Size).HasColumnName("Penis_Size");
        });
    }
}
