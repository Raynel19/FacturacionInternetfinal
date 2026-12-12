using FacturacionInternet.Application.Contract;
using FacturacionInternet.Domain.Entities;
using FacturacionInternet.Infrastructure.Interfaces;
using FacturacionInternet.Infrastructure.Models;

namespace FacturacionInternet.Application.Services;

public class FacturaService : IFacturaService
{
    private readonly IFacturaRepository _repository;
    private readonly IClienteRepository _clienteRepository;

    public FacturaService(
        IFacturaRepository repository,
        IClienteRepository clienteRepository)
    {
        _repository = repository;
        _clienteRepository = clienteRepository;
    }

    public async Task<List<FacturaDto>> GetAllAsync()
    {
        var facturas = await _repository.GetAllAsync();

        return facturas.Select(MapToDto).ToList();
    }

    public async Task<FacturaDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        var factura = await _repository.GetByIdAsync(id);

        return factura == null ? null : MapToDto(factura);
    }

    public async Task<List<FacturaDto>> GetByClienteAsync(int clienteId)
    {
        if (clienteId <= 0)
            throw new ArgumentException("El ID del cliente debe ser mayor que cero.");

        var facturas = await _repository.GetByClienteAsync(clienteId);

        return facturas.Select(MapToDto).ToList();
    }

    public async Task<FacturaDto> CreateAsync(FacturaDto dto)
    {
        Validate(dto);

        var cliente = await _clienteRepository.GetByIdAsync(dto.ClienteId);

        if (cliente == null)
            throw new ArgumentException("El cliente no existe.");

        var factura = new Factura
        {
            ClienteId = dto.ClienteId,
            Monto = dto.Monto,
            FechaEmision = dto.FechaEmision,
            FechaVencimiento = dto.FechaVencimiento,
            Estado = "Pendiente"
        };

        await _repository.AddAsync(factura);

        dto.Id = factura.Id;
        dto.Estado = factura.Estado;
        dto.ClienteNombre = cliente.Nombre;

        return dto;
    }

    public async Task<bool> UpdateAsync(int id, FacturaDto dto)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        Validate(dto);

        var factura = await _repository.GetByIdAsync(id);

        if (factura == null)
            return false;

        var cliente = await _clienteRepository.GetByIdAsync(dto.ClienteId);

        if (cliente == null)
            throw new ArgumentException("El cliente no existe.");

        factura.ClienteId = dto.ClienteId;
        factura.Monto = dto.Monto;
        factura.FechaEmision = dto.FechaEmision;
        factura.FechaVencimiento = dto.FechaVencimiento;

        await _repository.UpdateAsync(factura);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        var factura = await _repository.GetByIdAsync(id);

        if (factura == null)
            return false;

        await _repository.DeleteAsync(factura);

        return true;
    }

    private static FacturaDto MapToDto(Factura factura)
    {
        return new FacturaDto
        {
            Id = factura.Id,
            ClienteId = factura.ClienteId,
            Monto = factura.Monto,
            FechaEmision = factura.FechaEmision,
            FechaVencimiento = factura.FechaVencimiento,
            Estado = factura.Estado,
            ClienteNombre = factura.Cliente?.Nombre
        };
    }

    private static void Validate(FacturaDto dto)
    {
        if (dto == null)
            throw new ArgumentException("Los datos de la factura son obligatorios.");

        if (dto.ClienteId <= 0)
            throw new ArgumentException("Debe seleccionar un cliente.");

        if (dto.Monto <= 0)
            throw new ArgumentException("El monto debe ser mayor que cero.");

        if (dto.FechaEmision == default)
            throw new ArgumentException("La fecha de emisión es obligatoria.");

        if (dto.FechaVencimiento == default)
            throw new ArgumentException("La fecha de vencimiento es obligatoria.");

        if (dto.FechaVencimiento.Date < dto.FechaEmision.Date)
            throw new ArgumentException("La fecha de vencimiento no puede ser anterior a la fecha de emisión.");
    }
}