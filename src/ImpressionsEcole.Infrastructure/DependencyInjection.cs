using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Infrastructure.Persistence;
using ImpressionsEcole.Infrastructure.Requetes;
using ImpressionsEcole.Infrastructure.Security;
using ImpressionsEcole.Infrastructure.Services;
using ImpressionsEcole.Infrastructure.Stockage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ImpressionsEcole.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(o => o.UseNpgsql(
            config.GetConnectionString("Default"),
            npg => npg.EnableRetryOnFailure(3))); // Neon peut mettre une seconde à se réveiller
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.Configure<JwtOptions>(config.GetSection(JwtOptions.Section));
        services.Configure<GoogleDriveOptions>(config.GetSection(GoogleDriveOptions.Section));

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IPinHasher, PinHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddScoped<IDoublonFinder, DoublonFinder>();
        services.AddScoped<IRechercheDemandes, RechercheDemandes>();
        services.AddHttpClient();
        services.AddSingleton<IStockageFichiers, GoogleDriveStockage>();
        return services;
    }
}
