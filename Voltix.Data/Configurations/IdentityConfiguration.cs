using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Voltix.Data.Entities;

namespace Voltix.Data.Configurations;

/// <summary>
/// The Identity tables (AspNetUsers, AspNetRoles, AspNetUserRoles, the claims,
/// logins and tokens) are created by IdentityDbContext. This only adds the
/// shop's own columns to AspNetUsers.
/// </summary>
public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.FirstName).HasMaxLength(60).IsRequired();
        builder.Property(u => u.LastName).HasMaxLength(60).IsRequired();
        builder.Property(u => u.IsActive).HasDefaultValue(true);
        builder.Property(u => u.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.ToTable("AspNetUsers", t =>
        {
            t.HasCheckConstraint("CK_AspNetUsers_FirstName", "LEN([FirstName]) > 0");
            t.HasCheckConstraint("CK_AspNetUsers_LastName", "LEN([LastName]) > 0");
        });
    }
}
