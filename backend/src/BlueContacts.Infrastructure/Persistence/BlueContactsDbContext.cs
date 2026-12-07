using BlueContacts.Domain.Contacts;
using BlueContacts.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlueContacts.Infrastructure.Persistence;

public sealed class BlueContactsDbContext(DbContextOptions<BlueContactsDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Contact> Contacts => Set<Contact>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Contact>(entity =>
        {
            entity.ToTable("contacts");
            entity.HasKey(contact => contact.Id);
            entity.Property(contact => contact.Id).HasColumnName("id");
            entity.Property(contact => contact.OwnerId).HasColumnName("owner_id").IsRequired();
            entity.Property(contact => contact.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(contact => contact.Email).HasColumnName("email").HasMaxLength(254).IsRequired();
            entity.Property(contact => contact.NormalizedEmail).HasColumnName("normalized_email").HasMaxLength(254).IsRequired();
            entity.Property(contact => contact.Phone).HasColumnName("phone").HasMaxLength(11).IsRequired();
            entity.Property(contact => contact.IsFavorite).HasColumnName("is_favorite").IsRequired();
            entity.Property(contact => contact.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
            entity.Property(contact => contact.UpdatedAtUtc).HasColumnName("updated_at_utc").IsRequired();
            entity.HasIndex(contact => new { contact.OwnerId, contact.NormalizedEmail })
                .IsUnique()
                .HasDatabaseName("ux_contacts_owner_normalized_email");
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(contact => contact.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
