using FacturacionInternet.Domain.Enums;

namespace FacturacionInternet.Domain.Entities;

public class PagoEfectivo : Pago
{
    public override MetodoPago Metodo => MetodoPago.Efectivo;

    protected PagoEfectivo() { }

    public PagoEfectivo(int facturaId, decimal monto)
        : this(facturaId, monto, DateTime.Today, string.Empty) { }

    public PagoEfectivo(int facturaId, decimal monto, DateTime fechaPago, string referencia)
        : base(facturaId, monto, fechaPago, referencia)
    {
        Validar();
    }

    public override decimal CalcularComision() => 0m;
}
