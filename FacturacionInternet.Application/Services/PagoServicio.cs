using FacturacionInternet.Application.DTOs;
using FacturacionInternet.Application.Interfaces;
using FacturacionInternet.Application.Mapeos;
using FacturacionInternet.Domain.Entities;
using FacturacionInternet.Domain.Enums;
using FacturacionInternet.Domain.Exceptions;
using FacturacionInternet.Domain.Interfaces;

namespace FacturacionInternet.Application.Services;

public class PagoServicio : IPagoServicio
{
    private readonly IPagoRepositorio _pagos;
    private readonly IFacturaRepositorio _facturas;
    private readonly IUnidadDeTrabajo _uow;

    public PagoServicio(IPagoRepositorio pagos, IFacturaRepositorio facturas, IUnidadDeTrabajo uow)
    {
        _pagos = pagos;
        _facturas = facturas;
        _uow = uow;
    }

    public async Task<List<PagoDto>> ListarAsync(CancellationToken ct = default)
    {
        var lista = await _pagos.ObtenerConDetalleAsync(ct);
        return lista.OrderByDescending(p => p.FechaPago).ThenByDescending(p => p.Id).Select(p => p.ToDto()).ToList();
    }

    public async Task<PagoDto> RegistrarAsync(PagoCrearDto dto, CancellationToken ct = default)
    {
        var factura = await _facturas.ObtenerConDetallePorIdAsync(dto.FacturaId, ct)
                      ?? throw new NoEncontradoException("Factura", dto.FacturaId);

        var hoy = DateTime.Today;
        var referencia = dto.Referencia ?? string.Empty;

        // Polimorfismo: cada método de pago es una clase distinta.
        Pago pago = dto.Metodo switch
        {
            MetodoPago.Efectivo => new PagoEfectivo(factura.Id, dto.Monto, hoy, referencia),
            MetodoPago.Tarjeta => new PagoTarjeta(factura.Id, dto.Monto, hoy, referencia, dto.UltimosDigitos ?? string.Empty),
            MetodoPago.Transferencia => new PagoTransferencia(factura.Id, dto.Monto, hoy, referencia, dto.Banco ?? string.Empty),
            _ => throw new DominioException("Método de pago no soportado.")
        };

        factura.AplicarPago(pago); // valida monto, balance y actualiza el estado
        await _pagos.AgregarAsync(pago, ct);
        await _uow.GuardarCambiosAsync(ct);

        return pago.ToDto(factura);
    }
}
