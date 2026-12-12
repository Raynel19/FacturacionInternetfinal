using FacturacionInternet.Application.DTOs;
using FacturacionInternet.Domain.Entities;

namespace FacturacionInternet.Application.Mapeos;

public static class Mapeo
{
    public static ClienteDto ToDto(this Cliente c) =>
        new(c.Id, c.Nombre, c.Apellido, c.NombreCompleto, c.Cedula, c.Telefono, c.Email, c.Direccion, c.Estado.ToString());

    public static PlanDto ToDto(this PlanInternet p)
    {
        var empresarial = p as PlanEmpresarial;
        return new PlanDto(p.Id, p.Nombre, p.Categoria, p.VelocidadMbps, p.PrecioBase, p.CalcularPrecioMensual(),
            empresarial?.CargoIpFija, empresarial?.SlaHoras);
    }

    public static ContratoDto ToDto(this Contrato c) =>
        new(c.Id, c.ClienteId, c.Cliente.NombreCompleto, c.PlanId, c.Plan.Nombre, c.Plan.CalcularPrecioMensual(),
            c.FechaInicio, c.DiaCorte, c.DireccionInstalacion, c.Estado.ToString());

    public static FacturaDto ToDto(this Factura f) =>
        new(f.Id, f.Numero, f.ContratoId, f.Contrato.Cliente.NombreCompleto, f.Contrato.Plan.Nombre,
            $"{f.Anio}-{f.Mes:D2}", f.FechaEmision, f.FechaVencimiento, f.Subtotal, f.Itbis, f.Mora,
            f.Total, f.MontoPagado, f.Balance, f.Estado.ToString());

    /// <summary>Usa la factura cargada en la propia entidad.</summary>
    public static PagoDto ToDto(this Pago p) => p.ToDto(p.Factura);

    /// <summary>Sobrecarga: usa una factura ya cargada (útil al registrar un pago nuevo).</summary>
    public static PagoDto ToDto(this Pago p, Factura f) =>
        new(p.Id, p.FacturaId, f.Numero, f.Contrato.Cliente.NombreCompleto, p.Monto, p.CalcularComision(),
            p.MontoNeto, p.Metodo.ToString(), p.FechaPago, p.Referencia);
}
