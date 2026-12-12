using FacturacionInternet.Application.DTOs;
using FacturacionInternet.Application.Interfaces;
using FacturacionInternet.Application.Mapeos;
using FacturacionInternet.Domain.Entities;
using FacturacionInternet.Domain.Enums;
using FacturacionInternet.Domain.Exceptions;
using FacturacionInternet.Domain.Interfaces;

namespace FacturacionInternet.Application.Services;

public class FacturaServicio : IFacturaServicio
{
    private readonly IFacturaRepositorio _facturas;
    private readonly IContratoRepositorio _contratos;
    private readonly IUnidadDeTrabajo _uow;

    public FacturaServicio(IFacturaRepositorio facturas, IContratoRepositorio contratos, IUnidadDeTrabajo uow)
    {
        _facturas = facturas;
        _contratos = contratos;
        _uow = uow;
    }

    public async Task<List<FacturaDto>> ListarAsync(CancellationToken ct = default)
    {
        var lista = await _facturas.ObtenerConDetalleAsync(ct);

        // Antes de mostrar, se recalculan mora y estado (vencidas) con la fecha de hoy.
        var hoy = DateTime.Today;
        foreach (var f in lista) f.ActualizarEstado(hoy);
        await _uow.GuardarCambiosAsync(ct);

        return lista.OrderByDescending(f => f.FechaEmision).ThenBy(f => f.Numero).Select(f => f.ToDto()).ToList();
    }

    public async Task<FacturaDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var f = await _facturas.ObtenerConDetallePorIdAsync(id, ct) ?? throw new NoEncontradoException("Factura", id);
        f.ActualizarEstado(DateTime.Today);
        await _uow.GuardarCambiosAsync(ct);
        return f.ToDto();
    }

    public Task<GenerarFacturasResultadoDto> GenerarMensualAsync(CancellationToken ct = default) =>
        GenerarMensualAsync(DateTime.Today.Year, DateTime.Today.Month, ct);

    public async Task<GenerarFacturasResultadoDto> GenerarMensualAsync(int anio, int mes, CancellationToken ct = default)
    {
        if (mes < 1 || mes > 12) throw new DominioException("El mes debe estar entre 1 y 12.");
        if (anio < 2000 || anio > 2100) throw new DominioException("El año no es válido.");

        var diasMes = DateTime.DaysInMonth(anio, mes);
        var finPeriodo = new DateTime(anio, mes, diasMes);
        var yaFacturados = await _facturas.ContratosConFacturaAsync(anio, mes, ct);
        var contratos = await _contratos.ObtenerConDetalleAsync(ct);

        int generadas = 0, omitidas = 0;
        foreach (var c in contratos.Where(c => c.Estado == EstadoContrato.Activo))
        {
            if (c.FechaInicio.Date > finPeriodo || yaFacturados.Contains(c.Id))
            {
                omitidas++;
                continue;
            }

            var emision = new DateTime(anio, mes, Math.Min(c.DiaCorte, diasMes));
            var factura = new Factura(c.Id, anio, mes, c.Plan.CalcularSubtotal(), emision);
            await _facturas.AgregarAsync(factura, ct);
            generadas++;
        }

        await _uow.GuardarCambiosAsync(ct);
        return new GenerarFacturasResultadoDto(generadas, omitidas);
    }
}
