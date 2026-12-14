using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Voltix.Data.Entities;

namespace Voltix.Data.Configurations;

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.ToTable("ContactMessages");
        builder.HasKey(m => m.ContactMessageId);
        builder.Property(m => m.Name).HasMaxLength(120).IsRequired();
        builder.Property(m => m.Email).HasMaxLength(200).IsRequired();
        builder.Property(m => m.Message).HasMaxLength(2000).IsRequired();
        builder.Property(m => m.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.HasIndex(m => m.CreatedAt).IsDescending(true);
    }
}
