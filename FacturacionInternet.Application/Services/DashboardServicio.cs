using FacturacionInternet.Application.DTOs;
using FacturacionInternet.Application.Interfaces;
using FacturacionInternet.Domain.Enums;
using FacturacionInternet.Domain.Interfaces;

namespace FacturacionInternet.Application.Services;

public class DashboardServicio : IDashboardServicio
{
    private readonly IClienteRepositorio _clientes;
    private readonly IContratoRepositorio _contratos;
    private readonly IFacturaRepositorio _facturas;
    private readonly IPagoRepositorio _pagos;

    public DashboardServicio(IClienteRepositorio clientes, IContratoRepositorio contratos,
        IFacturaRepositorio facturas, IPagoRepositorio pagos)
    {
        _clientes = clientes;
        _contratos = contratos;
        _facturas = facturas;
        _pagos = pagos;
    }

    public async Task<DashboardDto> ObtenerAsync(CancellationToken ct = default)
    {
        var hoy = DateTime.Today;
        var clientes = await _clientes.ObtenerTodosAsync(ct);
        var contratos = await _contratos.ObtenerTodosAsync(ct);
        var facturas = await _facturas.ObtenerTodosAsync(ct);
        var pagos = await _pagos.ObtenerTodosAsync(ct);

        foreach (var f in facturas) f.ActualizarEstado(hoy); // solo en memoria, no se guarda

        var abiertas = facturas.Where(f => f.Estado != EstadoFactura.Pagada).ToList();

        return new DashboardDto(
            ClientesActivos: clientes.Count(c => c.Activo && c.Estado == EstadoCliente.Activo),
            ContratosActivos: contratos.Count(c => c.Estado == EstadoContrato.Activo),
            FacturasPendientes: abiertas.Count(f => f.Estado != EstadoFactura.Vencida),
            FacturasVencidas: abiertas.Count(f => f.Estado == EstadoFactura.Vencida),
            MontoPorCobrar: abiertas.Sum(f => f.Balance),
            CobradoEsteMes: pagos.Where(p => p.FechaPago.Year == hoy.Year && p.FechaPago.Month == hoy.Month).Sum(p => p.Monto));
    }
}
