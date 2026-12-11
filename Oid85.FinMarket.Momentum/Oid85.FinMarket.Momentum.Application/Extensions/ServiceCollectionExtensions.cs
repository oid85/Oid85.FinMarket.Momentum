using Microsoft.Extensions.DependencyInjection;
using Oid85.FinMarket.Momentum.Application.Interfaces.Services;
using Oid85.FinMarket.Momentum.Application.Models;
using Oid85.FinMarket.Momentum.Application.Services;
using Oid85.FinMarket.Momentum.Application.Strategies;

namespace Oid85.FinMarket.Momentum.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static void ConfigureApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IDataService, DataService>();
        services.AddScoped<IMonitorService, MonitorService>();
        services.AddScoped<IBacktestService, BacktestService>();

        services.AddKeyedTransient<Strategy, LifeShareClassic>(nameof(LifeShareClassic));
        services.AddKeyedTransient<Strategy, BreakEvenStop>(nameof(BreakEvenStop));
        services.AddKeyedTransient<Strategy, TrailStop>(nameof(TrailStop));
        services.AddKeyedTransient<Strategy, UpdateStop>(nameof(UpdateStop));
        services.AddKeyedTransient<Strategy, EtfClassic>(nameof(EtfClassic));
    }
}