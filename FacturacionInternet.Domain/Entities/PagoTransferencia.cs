using FacturacionInternet.Domain.Common;
using FacturacionInternet.Domain.Enums;

namespace FacturacionInternet.Domain.Entities;

public class PagoTransferencia : Pago
{
    public string Banco { get; private set; } = string.Empty;

    public override MetodoPago Metodo => MetodoPago.Transferencia;

    protected PagoTransferencia() { }

    public PagoTransferencia(int facturaId, decimal monto, DateTime fechaPago, string referencia, string banco)
        : base(facturaId, monto, fechaPago, referencia)
    {
        Banco = (banco ?? string.Empty).Trim();
        Validar();
    }

    public override void Validar()
    {
        base.Validar();
        Guard.NoVacio(Banco, "Banco");
        Guard.NoVacio(Referencia, "Número de referencia");
    }

    public override decimal CalcularComision() => 0m;
}
