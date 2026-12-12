using FacturacionInternet.Domain.Common;
using FacturacionInternet.Domain.Enums;

namespace FacturacionInternet.Domain.Entities;

public class PagoTarjeta : Pago
{
    public string UltimosDigitos { get; private set; } = string.Empty;

    public override MetodoPago Metodo => MetodoPago.Tarjeta;

    protected PagoTarjeta() { }

    public PagoTarjeta(int facturaId, decimal monto, DateTime fechaPago, string referencia, string ultimosDigitos)
        : base(facturaId, monto, fechaPago, referencia)
    {
        UltimosDigitos = (ultimosDigitos ?? string.Empty).Trim();
        Validar();
    }

    public override void Validar()
    {
        base.Validar();
        if (UltimosDigitos.Length != 4 || !UltimosDigitos.All(char.IsDigit))
            throw new Exceptions.DominioException("Indique los últimos 4 dígitos de la tarjeta.");
    }

    public override decimal CalcularComision() => Math.Round(Monto * ReglasFacturacion.ComisionTarjeta, 2);
}
