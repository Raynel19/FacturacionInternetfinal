using FacturacionInternet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FacturacionInternet.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<PlanInternet> Planes => Set<PlanInternet>();
    public DbSet<Contrato> Contratos => Set<Contrato>();
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<Pago> Pagos => Set<Pago>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Carga automáticamente todas las clases de la carpeta Configuraciones.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
