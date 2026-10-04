using LL.Core.Constants;
using LL.Resources.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LL.CA.Configs
{
    public static class DbContextConfig
    {
        public static IServiceCollection AddDbContextConfig(this IServiceCollection services, IConfiguration config)
        {
            string? connectionString = config.GetConnectionString(Secrets.DefaultConnectionString);

            if (connectionString == null) throw new Exception("Connection String is null");

            NpgsqlConfig.EnableLegacyTimestampBehavior();
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

            return services;
        }
    }
}
