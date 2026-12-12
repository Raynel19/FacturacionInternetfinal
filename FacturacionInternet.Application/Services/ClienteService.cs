using FacturacionInternet.Application.Contract;
using FacturacionInternet.Domain.Entities;
using FacturacionInternet.Infrastructure.Interfaces;
using FacturacionInternet.Infrastructure.Models;

namespace FacturacionInternet.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ClienteDto>> GetAllAsync()
    {
        var clientes = await _repository.GetAllAsync();

        return clientes.Select(c => new ClienteDto
        {
            Id = c.Id,
            Nombre = c.Nombre,
            Cedula = c.Cedula,
            Telefono = c.Telefono,
            Direccion = c.Direccion,
            Correo = c.Correo,
            Activo = c.Activo,
            PlanInternetId = c.PlanInternetId,
            PlanNombre = c.PlanInternet?.Nombre
        }).ToList();
    }

    public async Task<ClienteDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        var cliente = await _repository.GetByIdAsync(id);

        if (cliente == null)
            return null;

        return MapToDto(cliente);
    }

    public async Task<ClienteDto?> GetByCedulaAsync(string cedula)
    {
        if (string.IsNullOrWhiteSpace(cedula))
            throw new ArgumentException("La cédula es obligatoria.");

        var cliente = await _repository.GetByCedulaAsync(cedula);

        return cliente == null ? null : MapToDto(cliente);
    }

    public async Task<ClienteDto> CreateAsync(ClienteDto dto)
    {
        Validate(dto);

        var existente = await _repository.GetByCedulaAsync(dto.Cedula);

        if (existente != null)
            throw new InvalidOperationException("La cédula ya está registrada.");

        var cliente = new Cliente
        {
            Nombre = dto.Nombre.Trim(),
            Cedula = dto.Cedula.Trim(),
            Telefono = dto.Telefono.Trim(),
            Direccion = dto.Direccion.Trim(),
            Correo = dto.Correo.Trim(),
            Activo = dto.Activo,
            PlanInternetId = dto.PlanInternetId
        };

        await _repository.AddAsync(cliente);

        return MapToDto(cliente);
    }

    public async Task<bool> UpdateAsync(int id, ClienteDto dto)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        Validate(dto);

        var cliente = await _repository.GetByIdAsync(id);

        if (cliente == null)
            return false;

        var existente = await _repository.GetByCedulaAsync(dto.Cedula);

        if (existente != null && existente.Id != id)
            throw new InvalidOperationException("La cédula ya pertenece a otro cliente.");

        cliente.Nombre = dto.Nombre.Trim();
        cliente.Cedula = dto.Cedula.Trim();
        cliente.Telefono = dto.Telefono.Trim();
        cliente.Direccion = dto.Direccion.Trim();
        cliente.Correo = dto.Correo.Trim();
        cliente.Activo = dto.Activo;
        cliente.PlanInternetId = dto.PlanInternetId;

        await _repository.UpdateAsync(cliente);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        var cliente = await _repository.GetByIdAsync(id);

        if (cliente == null)
            return false;

        await _repository.DeleteAsync(cliente);

        return true;
    }

    private static ClienteDto MapToDto(Cliente cliente)
    {
        return new ClienteDto
        {
            Id = cliente.Id,
            Nombre = cliente.Nombre,
            Cedula = cliente.Cedula,
            Telefono = cliente.Telefono,
            Direccion = cliente.Direccion,
            Correo = cliente.Correo,
            Activo = cliente.Activo,
            PlanInternetId = cliente.PlanInternetId,
            PlanNombre = cliente.PlanInternet?.Nombre
        };
    }

    private static void Validate(ClienteDto dto)
    {
        if (dto == null)
            throw new ArgumentException("Los datos del cliente son obligatorios.");

        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (dto.Nombre.Trim().Length > 100)
            throw new ArgumentException("El nombre no puede superar los 100 caracteres.");

        if (string.IsNullOrWhiteSpace(dto.Cedula))
            throw new ArgumentException("La cédula es obligatoria.");

        if (dto.Cedula.Trim().Length > 20)
            throw new ArgumentException("La cédula no puede superar los 20 caracteres.");

        if (string.IsNullOrWhiteSpace(dto.Telefono))
            throw new ArgumentException("El teléfono es obligatorio.");

        if (dto.Telefono.Trim().Length > 20)
            throw new ArgumentException("El teléfono no puede superar los 20 caracteres.");

        if (string.IsNullOrWhiteSpace(dto.Direccion))
            throw new ArgumentException("La dirección es obligatoria.");

        if (string.IsNullOrWhiteSpace(dto.Correo) ||
            !System.Net.Mail.MailAddress.TryCreate(dto.Correo, out _))
            throw new ArgumentException("El correo electrónico no es válido.");

        if (dto.Correo.Length > 150)
            throw new ArgumentException("El correo no puede superar los 150 caracteres.");

        if (dto.PlanInternetId <= 0)
            throw new ArgumentException("Debe seleccionar un plan de internet.");
    }
}