using FacturacionInternet.Application.DTOs;

namespace FacturacionInternet.Application.Interfaces;

public interface IClienteServicio
{
    Task<List<ClienteDto>> ListarAsync(CancellationToken ct = default);
    Task<ClienteDto> ObtenerAsync(int id, CancellationToken ct = default);
    Task<ClienteDto> CrearAsync(ClienteGuardarDto dto, CancellationToken ct = default);
    Task<ClienteDto> ActualizarAsync(int id, ClienteGuardarDto dto, CancellationToken ct = default);
    Task DesactivarAsync(int id, CancellationToken ct = default);
}

public interface IPlanServicio
{
    Task<List<PlanDto>> ListarAsync(CancellationToken ct = default);
    Task<PlanDto> CrearAsync(PlanGuardarDto dto, CancellationToken ct = default);
    Task<PlanDto> ActualizarAsync(int id, PlanGuardarDto dto, CancellationToken ct = default);
    Task DesactivarAsync(int id, CancellationToken ct = default);
}

public interface IContratoServicio
{
    Task<List<ContratoDto>> ListarAsync(CancellationToken ct = default);
    Task<ContratoDto> CrearAsync(ContratoCrearDto dto, CancellationToken ct = default);
    Task<ContratoDto> CambiarEstadoAsync(int id, string accion, CancellationToken ct = default);
}

public interface IFacturaServicio
{
    Task<List<FacturaDto>> ListarAsync(CancellationToken ct = default);
    Task<FacturaDto> ObtenerAsync(int id, CancellationToken ct = default);

    /// <summary>Sobrecarga 1: genera las facturas del mes actual.</summary>
    Task<GenerarFacturasResultadoDto> GenerarMensualAsync(CancellationToken ct = default);

    /// <summary>Sobrecarga 2: genera las facturas de un período específico.</summary>
    Task<GenerarFacturasResultadoDto> GenerarMensualAsync(int anio, int mes, CancellationToken ct = default);
}

public interface IPagoServicio
{
    Task<List<PagoDto>> ListarAsync(CancellationToken ct = default);
    Task<PagoDto> RegistrarAsync(PagoCrearDto dto, CancellationToken ct = default);
}

public interface IDashboardServicio
{
    Task<DashboardDto> ObtenerAsync(CancellationToken ct = default);
}
