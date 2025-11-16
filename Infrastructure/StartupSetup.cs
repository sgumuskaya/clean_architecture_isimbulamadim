using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class StartupSetup
{
    public static void AddDbContext(this IServiceCollection services, string connectionString) =>
        services.AddEntityFrameworkNpgsql()
            .AddDbContext<DatabaseContext>(options =>
                options.UseNpgsql(connectionString,
                    o => o.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery)
                        .CommandTimeout((int)TimeSpan.FromMinutes(15).TotalSeconds)));

}