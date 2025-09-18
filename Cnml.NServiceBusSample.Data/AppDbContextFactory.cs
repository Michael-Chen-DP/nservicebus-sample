using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cnml.NServiceBusSample.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var npgsqlConnectionString = "host=db";
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseConfiguredNpgsql(npgsqlConnectionString)
            .Options;
        return new(options);
    }
}
