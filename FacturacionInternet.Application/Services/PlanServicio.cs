using FacturacionInternet.Application.DTOs;
using FacturacionInternet.Application.Interfaces;
using FacturacionInternet.Application.Mapeos;
using FacturacionInternet.Domain.Entities;
using FacturacionInternet.Domain.Exceptions;
using FacturacionInternet.Domain.Interfaces;

namespace FacturacionInternet.Application.Services;

public class PlanServicio : IPlanServicio
{
    private readonly IRepositorio<PlanInternet> _planes;
    private readonly IUnidadDeTrabajo _uow;

    public PlanServicio(IRepositorio<PlanInternet> planes, IUnidadDeTrabajo uow)
    {
        _planes = planes;
        _uow = uow;
    }

    public async Task<List<PlanDto>> ListarAsync(CancellationToken ct = default)
    {
        var lista = await _planes.ObtenerTodosAsync(ct);
        return lista.Where(p => p.Activo).OrderBy(p => p.PrecioBase).Select(p => p.ToDto()).ToList();
    }

    public async Task<PlanDto> CrearAsync(PlanGuardarDto dto, CancellationToken ct = default)
    {
        // Polimorfismo: según el tipo se crea una clase hija distinta.
        PlanInternet plan = dto.Tipo.Trim().ToLowerInvariant() switch
        {
            "residencial" => new PlanResidencial(dto.Nombre, dto.VelocidadMbps, dto.PrecioBase),
            "empresarial" => new PlanEmpresarial(dto.Nombre, dto.VelocidadMbps, dto.PrecioBase,
                                 dto.CargoIpFija ?? 1500m, dto.SlaHoras ?? 4),
            _ => throw new DominioException("El tipo de plan debe ser Residencial o Empresarial.")
        };

        await _planes.AgregarAsync(plan, ct);
        await _uow.GuardarCambiosAsync(ct);
        return plan.ToDto();
    }

    public async Task<PlanDto> ActualizarAsync(int id, PlanGuardarDto dto, CancellationToken ct = default)
    {
        var plan = await BuscarAsync(id, ct);
        plan.Actualizar(dto.Nombre, dto.VelocidadMbps, dto.PrecioBase);
        await _uow.GuardarCambiosAsync(ct);
        return plan.ToDto();
    }

    public async Task DesactivarAsync(int id, CancellationToken ct = default)
    {
        var plan = await BuscarAsync(id, ct);
        plan.Desactivar();
        await _uow.GuardarCambiosAsync(ct);
    }

    private async Task<PlanInternet> BuscarAsync(int id, CancellationToken ct) =>
        await _planes.ObtenerPorIdAsync(id, ct) ?? throw new NoEncontradoException("Plan", id);
}
