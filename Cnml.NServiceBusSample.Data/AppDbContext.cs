using Cnml.NServiceBusSample.Messages;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Cnml.NServiceBusSample.Data;

public class AppDbContext(
    DbContextOptions<AppDbContext> options)
    : DbContext(options)
    , IDataProtectionKeyContext
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();
}
