using FacturacionInternet.Domain.Entities;
using FacturacionInternet.Domain.Interfaces;
using FacturacionInternet.Infrastructure.Data;
using FacturacionInternet.Infrastructure.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FacturacionInternet.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registra la conexión a SQL Server y todos los repositorios.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connectionString));

        services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        services.AddScoped<IRepositorio<PlanInternet>, Repositorio<PlanInternet>>();
        services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
        services.AddScoped<IContratoRepositorio, ContratoRepositorio>();
        services.AddScoped<IFacturaRepositorio, FacturaRepositorio>();
        services.AddScoped<IPagoRepositorio, PagoRepositorio>();
        return services;
    }
}
