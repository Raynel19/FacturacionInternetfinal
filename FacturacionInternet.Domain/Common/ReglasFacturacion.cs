namespace FacturacionInternet.Domain.Common;

/// <summary>Reglas de negocio de la facturación (valores centralizados).</summary>
public static class ReglasFacturacion
{
    public const decimal TasaItbis = 0.18m;        // ITBIS 18 %
    public const decimal PorcentajeMora = 0.05m;   // 5 % sobre subtotal + ITBIS
    public const int DiasParaVencer = 10;          // días entre emisión y vencimiento
    public const decimal ComisionTarjeta = 0.025m; // 2.5 % por pagos con tarjeta
}
