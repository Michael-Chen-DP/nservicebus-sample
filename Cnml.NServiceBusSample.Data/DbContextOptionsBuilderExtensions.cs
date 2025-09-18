using Cnml.NServiceBusSample.Messages;
using Microsoft.EntityFrameworkCore;

namespace Cnml.NServiceBusSample.Data;

public static class DbContextOptionsBuilderExtensions
{
    public static DbContextOptionsBuilder UseConfiguredNpgsql(
        this DbContextOptionsBuilder options,
        string connectionString)
        => options
            .UseNpgsql(
                connectionString,
                options => options
                    .MapEnum<OrderStatus>());

    public static DbContextOptionsBuilder<T> UseConfiguredNpgsql<T>(
        this DbContextOptionsBuilder<T> options,
        string connectionString)
        where T : DbContext
    {
        _ = ((DbContextOptionsBuilder)options)
            .UseConfiguredNpgsql(connectionString);
        return options;
    }
}
