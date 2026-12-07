using Microsoft.EntityFrameworkCore;

namespace BlueContacts.Infrastructure.Persistence;

public sealed class BlueContactsDbContext(DbContextOptions<BlueContactsDbContext> options) : DbContext(options);
