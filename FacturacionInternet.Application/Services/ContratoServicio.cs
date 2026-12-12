using FacturacionInternet.Application.DTOs;
using FacturacionInternet.Application.Interfaces;
using FacturacionInternet.Application.Mapeos;
using FacturacionInternet.Domain.Entities;
using FacturacionInternet.Domain.Enums;
using FacturacionInternet.Domain.Exceptions;
using FacturacionInternet.Domain.Interfaces;

namespace FacturacionInternet.Application.Services;

public class ContratoServicio : IContratoServicio
{
    private readonly IContratoRepositorio _contratos;
    private readonly IClienteRepositorio _clientes;
    private readonly IRepositorio<PlanInternet> _planes;
    private readonly IUnidadDeTrabajo _uow;

    public ContratoServicio(IContratoRepositorio contratos, IClienteRepositorio clientes,
        IRepositorio<PlanInternet> planes, IUnidadDeTrabajo uow)
    {
        _contratos = contratos;
        _clientes = clientes;
        _planes = planes;
        _uow = uow;
    }

    public async Task<List<ContratoDto>> ListarAsync(CancellationToken ct = default)
    {
        var lista = await _contratos.ObtenerConDetalleAsync(ct);
        return lista.OrderByDescending(c => c.Id).Select(c => c.ToDto()).ToList();
    }

    public async Task<ContratoDto> CrearAsync(ContratoCrearDto dto, CancellationToken ct = default)
    {
        var cliente = await _clientes.ObtenerPorIdAsync(dto.ClienteId, ct)
                      ?? throw new NoEncontradoException("Cliente", dto.ClienteId);
        if (!cliente.Activo || cliente.Estado != EstadoCliente.Activo)
            throw new DominioException("El cliente no está activo.");

        var plan = await _planes.ObtenerPorIdAsync(dto.PlanId, ct)
                   ?? throw new NoEncontradoException("Plan", dto.PlanId);
        if (!plan.Activo) throw new DominioException("El plan seleccionado no está disponible.");

        var contrato = new Contrato(cliente.Id, plan.Id, dto.FechaInicio ?? DateTime.Today,
            dto.DiaCorte, dto.DireccionInstalacion);

        await _contratos.AgregarAsync(contrato, ct);
        await _uow.GuardarCambiosAsync(ct);

        var completo = await _contratos.ObtenerConDetallePorIdAsync(contrato.Id, ct);
        return completo!.ToDto();
    }

    public async Task<ContratoDto> CambiarEstadoAsync(int id, string accion, CancellationToken ct = default)
    {
        var contrato = await _contratos.ObtenerConDetallePorIdAsync(id, ct)
                       ?? throw new NoEncontradoException("Contrato", id);

        switch (accion.Trim().ToLowerInvariant())
        {
            case "suspender": contrato.Suspender(); break;
            case "reactivar": contrato.Reactivar(); break;
            case "cancelar": contrato.Cancelar(); break;
            default: throw new DominioException("Acción inválida. Use: suspender, reactivar o cancelar.");
        }

        await _uow.GuardarCambiosAsync(ct);
        return contrato.ToDto();
    }
}
