using FacturacionInternet.Application.Interfaces;
using FacturacionInternet.Application.Services;

namespace FacturacionInternet.API.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>Registra los servicios de la capa Application.</summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IClienteServicio, ClienteServicio>();
        services.AddScoped<IPlanServicio, PlanServicio>();
        services.AddScoped<IContratoServicio, ContratoServicio>();
        services.AddScoped<IFacturaServicio, FacturaServicio>();
        services.AddScoped<IPagoServicio, PagoServicio>();
        services.AddScoped<IDashboardServicio, DashboardServicio>();
        return services;
    }
}
