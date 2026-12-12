using FacturacionInternet.Application.Contract;
using FacturacionInternet.Domain.Entities;
using FacturacionInternet.Infrastructure.Interfaces;
using FacturacionInternet.Infrastructure.Models;

namespace FacturacionInternet.Application.Services;

public class PagoService : IPagoService
{
    private readonly IPagoRepository _repository;
    private readonly IFacturaRepository _facturaRepository;

    public PagoService(
        IPagoRepository repository,
        IFacturaRepository facturaRepository)
    {
        _repository = repository;
        _facturaRepository = facturaRepository;
    }

    public async Task<List<PagoDto>> GetAllAsync()
    {
        var pagos = await _repository.GetAllAsync();

        return pagos.Select(MapToDto).ToList();
    }

    public async Task<PagoDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        var pago = await _repository.GetByIdAsync(id);

        return pago == null ? null : MapToDto(pago);
    }

    public async Task<List<PagoDto>> GetByFacturaAsync(int facturaId)
    {
        if (facturaId <= 0)
            throw new ArgumentException("El ID de la factura debe ser mayor que cero.");

        var pagos = await _repository.GetByFacturaAsync(facturaId);

        return pagos.Select(MapToDto).ToList();
    }

    public async Task<PagoDto> CreateAsync(PagoDto dto)
    {
        Validate(dto);

        var factura = await _facturaRepository.GetByIdAsync(dto.FacturaId);

        if (factura == null)
            throw new ArgumentException("La factura no existe.");

        var pago = new Pago
        {
            FacturaId = dto.FacturaId,
            Monto = dto.Monto,
            FechaPago = dto.FechaPago,
            Metodo = dto.Metodo.Trim()
        };

        await _repository.AddAsync(pago);

        dto.Id = pago.Id;

        return dto;
    }

    public async Task<bool> UpdateAsync(int id, PagoDto dto)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        Validate(dto);

        var pago = await _repository.GetByIdAsync(id);

        if (pago == null)
            return false;

        var factura = await _facturaRepository.GetByIdAsync(dto.FacturaId);

        if (factura == null)
            throw new ArgumentException("La factura no existe.");

        pago.FacturaId = dto.FacturaId;
        pago.Monto = dto.Monto;
        pago.FechaPago = dto.FechaPago;
        pago.Metodo = dto.Metodo.Trim();

        await _repository.UpdateAsync(pago);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        var pago = await _repository.GetByIdAsync(id);

        if (pago == null)
            return false;

        await _repository.DeleteAsync(pago);

        return true;
    }

    private static PagoDto MapToDto(Pago pago)
    {
        return new PagoDto
        {
            Id = pago.Id,
            FacturaId = pago.FacturaId,
            Monto = pago.Monto,
            FechaPago = pago.FechaPago,
            Metodo = pago.Metodo
        };
    }

    private static void Validate(PagoDto dto)
    {
        if (dto == null)
            throw new ArgumentException("Los datos del pago son obligatorios.");

        if (dto.FacturaId <= 0)
            throw new ArgumentException("Debe seleccionar una factura.");

        if (dto.Monto <= 0)
            throw new ArgumentException("El monto debe ser mayor que cero.");

        if (dto.FechaPago == default)
            throw new ArgumentException("La fecha del pago es obligatoria.");

        if (string.IsNullOrWhiteSpace(dto.Metodo))
            throw new ArgumentException("El método de pago es obligatorio.");

        if (dto.Metodo.Length > 50)
            throw new ArgumentException("El método de pago no puede superar los 50 caracteres.");
    }
}