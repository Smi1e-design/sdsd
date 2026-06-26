using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Maza.Application.Abstractions.Auth;
using Maza.Application.Abstractions.Persistence;
using Maza.Application.Abstractions.Search;
using Maza.Infrastructure.Auth;
using Maza.Infrastructure.Configuration;
using Maza.Infrastructure.Persistence;
using Maza.Infrastructure.Services;

namespace Maza.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        var postgreSqlConnection = configuration.GetConnectionString("PostgreSql")
            ?? "Host=localhost;Port=5432;Database=maza;Username=postgres;Password=postgres";

        var redisConnection = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        var enableHangfire = configuration.GetValue("Hangfire:Enabled", false);

        services.AddDbContext<MazaDbContext>(options => options.UseNpgsql(postgreSqlConnection));
        services.AddScoped<IMazaDbContext>(provider => provider.GetRequiredService<MazaDbContext>());
        services.AddStackExchangeRedisCache(options => options.Configuration = redisConnection);

        if (enableHangfire)
        {
            services.AddHangfire(configuration => configuration.UsePostgreSqlStorage(options => options.UseNpgsqlConnection(postgreSqlConnection)));
            services.AddHangfireServer();
        }

        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped<IVenueSearchService, VenueSearchService>();

        return services;
    }
}
