using FacturacionInternet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FacturacionInternet.Infrastructure.Data;

/// <summary>Carga datos de demostración la primera vez que se crea la base de datos.</summary>
public static class DbInicializador
{
    public static async Task SembrarAsync(AppDbContext db)
    {
        if (await db.Planes.AnyAsync()) return;

        db.Planes.AddRange(
            new PlanResidencial("Hogar Básico", 10, 800m),
            new PlanResidencial("Hogar Plus", 30, 1200m),
            new PlanResidencial("Hogar Max", 100, 2000m),
            new PlanEmpresarial("Pyme 200", 200, 6000m, 1500m, 4));

        db.Clientes.AddRange(
            new Cliente("María", "Gómez", "40200000011", "Av. Principal #10, Santo Domingo", "809-555-0101", "maria@ejemplo.com"),
            new Cliente("Carlos", "Ramírez", "40200000022", "Calle 5 #22, Santiago", "829-555-0102", "carlos@ejemplo.com"),
            new Cliente("Luis", "Fernández", "40200000033", "Plaza Central, Local 4, La Vega", "849-555-0103", "luis@ejemplo.com"));
        await db.SaveChangesAsync();

        var planes = await db.Planes.OrderBy(p => p.Id).ToListAsync();
        var clientes = await db.Clientes.OrderBy(c => c.Id).ToListAsync();
        var hoy = DateTime.Today;

        db.Contratos.AddRange(
            new Contrato(clientes[0].Id, planes[1].Id, hoy.AddMonths(-3), 5, clientes[0].Direccion),
            new Contrato(clientes[1].Id, planes[0].Id, hoy.AddMonths(-2), 15, clientes[1].Direccion),
            new Contrato(clientes[2].Id, planes[3].Id, hoy.AddMonths(-1), 1, clientes[2].Direccion));
        await db.SaveChangesAsync();
    }
}
