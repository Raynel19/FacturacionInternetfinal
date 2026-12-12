using FacturacionInternet.Application.DTOs;
using FacturacionInternet.Application.Interfaces;
using FacturacionInternet.Application.Mapeos;
using FacturacionInternet.Domain.Entities;
using FacturacionInternet.Domain.Enums;
using FacturacionInternet.Domain.Exceptions;
using FacturacionInternet.Domain.Interfaces;

namespace FacturacionInternet.Application.Services;

public class ClienteServicio : IClienteServicio
{
    private readonly IClienteRepositorio _clientes;
    private readonly IUnidadDeTrabajo _uow;

    public ClienteServicio(IClienteRepositorio clientes, IUnidadDeTrabajo uow)
    {
        _clientes = clientes;
        _uow = uow;
    }

    public async Task<List<ClienteDto>> ListarAsync(CancellationToken ct = default)
    {
        var lista = await _clientes.ObtenerTodosAsync(ct);
        return lista.Where(c => c.Activo).OrderBy(c => c.Nombre).Select(c => c.ToDto()).ToList();
    }

    public async Task<ClienteDto> ObtenerAsync(int id, CancellationToken ct = default) =>
        (await BuscarAsync(id, ct)).ToDto();

    public async Task<ClienteDto> CrearAsync(ClienteGuardarDto dto, CancellationToken ct = default)
    {
        var cedula = Persona.LimpiarCedula(dto.Cedula);
        if (await _clientes.ExisteCedulaAsync(cedula, null, ct))
            throw new DominioException("Ya existe un cliente con esa cédula.");

        var cliente = new Cliente(dto.Nombre, dto.Apellido, dto.Cedula, dto.Direccion,
            dto.Telefono ?? string.Empty, dto.Email ?? string.Empty);

        await _clientes.AgregarAsync(cliente, ct);
        await _uow.GuardarCambiosAsync(ct);
        return cliente.ToDto();
    }

    public async Task<ClienteDto> ActualizarAsync(int id, ClienteGuardarDto dto, CancellationToken ct = default)
    {
        var cliente = await BuscarAsync(id, ct);
        var cedula = Persona.LimpiarCedula(dto.Cedula);
        if (await _clientes.ExisteCedulaAsync(cedula, id, ct))
            throw new DominioException("Ya existe otro cliente con esa cédula.");

        cliente.ActualizarDatos(dto.Nombre, dto.Apellido, dto.Cedula, dto.Direccion,
            dto.Telefono ?? string.Empty, dto.Email ?? string.Empty);
        await _uow.GuardarCambiosAsync(ct);
        return cliente.ToDto();
    }

    public async Task DesactivarAsync(int id, CancellationToken ct = default)
    {
        var cliente = await BuscarAsync(id, ct);
        cliente.Desactivar();
        cliente.CambiarEstado(EstadoCliente.Inactivo);
        await _uow.GuardarCambiosAsync(ct);
    }

    private async Task<Cliente> BuscarAsync(int id, CancellationToken ct) =>
        await _clientes.ObtenerPorIdAsync(id, ct) ?? throw new NoEncontradoException("Cliente", id);
}
