using FacturacionInternet.Domain.Common;

namespace FacturacionInternet.Domain.Entities;

public class PlanEmpresarial : PlanInternet
{
    public decimal CargoIpFija { get; private set; }
    public int SlaHoras { get; private set; }

    public override string Categoria => "Empresarial";

    protected PlanEmpresarial() { }

    /// <summary>Constructor con valores empresariales por defecto (IP fija 1,500 y SLA de 4 horas).</summary>
    public PlanEmpresarial(string nombre, int velocidadMbps, decimal precioBase)
        : this(nombre, velocidadMbps, precioBase, 1500m, 4) { }

    public PlanEmpresarial(string nombre, int velocidadMbps, decimal precioBase, decimal cargoIpFija, int slaHoras)
        : base(nombre, velocidadMbps, precioBase)
    {
        CargoIpFija = cargoIpFija;
        SlaHoras = slaHoras;
        Validar();
    }

    public override void Validar()
    {
        base.Validar();
        if (CargoIpFija < 0) throw new Exceptions.DominioException("El cargo de IP fija no puede ser negativo.");
        Guard.Mayor(SlaHoras, 0, "SLA (horas)");
    }

    /// <summary>El plan empresarial suma el cargo de IP fija al precio base.</summary>
    public override decimal CalcularSubtotal() => PrecioBase + CargoIpFija;
}
