using FacturacionInternet.Domain.Common;
using FacturacionInternet.Domain.Enums;
using FacturacionInternet.Domain.Exceptions;

namespace FacturacionInternet.Domain.Entities;

/// <summary>Acuerdo entre un cliente y la empresa por un plan de internet.</summary>
public class Contrato : EntidadBase
{
    public int ClienteId { get; private set; }
    public Cliente Cliente { get; private set; } = null!;
    public int PlanId { get; private set; }
    public PlanInternet Plan { get; private set; } = null!;
    public DateTime FechaInicio { get; private set; }
    public int DiaCorte { get; private set; }
    public string DireccionInstalacion { get; private set; } = string.Empty;
    public EstadoContrato Estado { get; private set; } = EstadoContrato.Activo;
    public ICollection<Factura> Facturas { get; private set; } = new List<Factura>();

    protected Contrato() { }

    /// <summary>Constructor corto: inicia hoy y el día de corte es el día actual (máx. 28).</summary>
    public Contrato(int clienteId, int planId, string direccionInstalacion)
        : this(clienteId, planId, DateTime.Today, Math.Min(DateTime.Today.Day, 28), direccionInstalacion) { }

    public Contrato(int clienteId, int planId, DateTime fechaInicio, int diaCorte, string direccionInstalacion)
    {
        ClienteId = clienteId;
        PlanId = planId;
        FechaInicio = fechaInicio.Date;
        DiaCorte = diaCorte;
        DireccionInstalacion = (direccionInstalacion ?? string.Empty).Trim();
        Validar();
    }

    public override void Validar()
    {
        Guard.Mayor(ClienteId, 0, "Cliente");
        Guard.Mayor(PlanId, 0, "Plan");
        Guard.Rango(DiaCorte, 1, 28, "Día de corte");
        Guard.NoVacio(DireccionInstalacion, "Dirección de instalación");
    }

    public void Suspender()
    {
        if (Estado == EstadoContrato.Cancelado) throw new DominioException("Un contrato cancelado no se puede suspender.");
        Estado = EstadoContrato.Suspendido;
    }

    public void Reactivar()
    {
        if (Estado == EstadoContrato.Cancelado) throw new DominioException("Un contrato cancelado no se puede reactivar.");
        Estado = EstadoContrato.Activo;
    }

    public void Cancelar() => Estado = EstadoContrato.Cancelado;
}
