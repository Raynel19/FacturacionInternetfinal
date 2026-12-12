using FacturacionInternet.Domain.Entities;

namespace FacturacionInternet.Domain.Interfaces;

public interface IRepositorio<T> where T : EntidadBase
{
    Task<T?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<List<T>> ObtenerTodosAsync(CancellationToken ct = default);
    Task AgregarAsync(T entidad, CancellationToken ct = default);
}

public interface IClienteRepositorio : IRepositorio<Cliente>
{
    Task<bool> ExisteCedulaAsync(string cedula, int? excluirId = null, CancellationToken ct = default);
}

public interface IContratoRepositorio : IRepositorio<Contrato>
{
    /// <summary>Contratos con su Cliente y Plan cargados.</summary>
    Task<List<Contrato>> ObtenerConDetalleAsync(CancellationToken ct = default);
    Task<Contrato?> ObtenerConDetallePorIdAsync(int id, CancellationToken ct = default);
}

public interface IFacturaRepositorio : IRepositorio<Factura>
{
    Task<List<Factura>> ObtenerConDetalleAsync(CancellationToken ct = default);
    Task<Factura?> ObtenerConDetallePorIdAsync(int id, CancellationToken ct = default);
    Task<HashSet<int>> ContratosConFacturaAsync(int anio, int mes, CancellationToken ct = default);
}

public interface IPagoRepositorio : IRepositorio<Pago>
{
    Task<List<Pago>> ObtenerConDetalleAsync(CancellationToken ct = default);
}

public interface IUnidadDeTrabajo
{
    Task<int> GuardarCambiosAsync(CancellationToken ct = default);
}
