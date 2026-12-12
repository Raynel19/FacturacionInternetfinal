namespace FacturacionInternet.Domain.Entities;

public class PlanResidencial : PlanInternet
{
    public override string Categoria => "Residencial";

    protected PlanResidencial() { }

    public PlanResidencial(string nombre, int velocidadMbps, decimal precioBase)
        : base(nombre, velocidadMbps, precioBase)
    {
        Validar();
    }

    public override decimal CalcularSubtotal() => PrecioBase;
}
