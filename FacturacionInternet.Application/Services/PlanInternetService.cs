using FacturacionInternet.Application.Contract;
using FacturacionInternet.Infrastructure.Interfaces;
using FacturacionInternet.Infrastructure.Models;

namespace FacturacionInternet.Application.Services;

public class PlanInternetService : IPlanInternetService
{
    private readonly IPlanInternetRepository _repository;

    public PlanInternetService(IPlanInternetRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PlanInternetDto>> GetAllAsync()
    {
        var planes = await _repository.GetAllAsync();

        return planes.Select(p => new PlanInternetDto
        {
            Id = p.Id,
            Nombre = p.Nombre,
            VelocidadMbps = p.VelocidadMbps,
            PrecioMensual = p.PrecioMensual,
            Activo = p.Activo
        }).ToList();
    }

    public async Task<PlanInternetDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        var plan = await _repository.GetByIdAsync(id);

        if (plan == null)
            return null;

        return new PlanInternetDto
        {
            Id = plan.Id,
            Nombre = plan.Nombre,
            VelocidadMbps = plan.VelocidadMbps,
            PrecioMensual = plan.PrecioMensual,
            Activo = plan.Activo
        };
    }

    public async Task<PlanInternetDto> CreateAsync(PlanInternetDto dto)
    {
        Validate(dto);

        var plan = new FacturacionInternet.Domain.Entities.PlanInternet
        {
            Nombre = dto.Nombre.Trim(),
            VelocidadMbps = dto.VelocidadMbps,
            PrecioMensual = dto.PrecioMensual,
            Activo = dto.Activo
        };

        await _repository.AddAsync(plan);

        dto.Id = plan.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, PlanInternetDto dto)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        Validate(dto);

        var plan = await _repository.GetByIdAsync(id);

        if (plan == null)
            return false;

        plan.Nombre = dto.Nombre.Trim();
        plan.VelocidadMbps = dto.VelocidadMbps;
        plan.PrecioMensual = dto.PrecioMensual;
        plan.Activo = dto.Activo;

        await _repository.UpdateAsync(plan);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        var plan = await _repository.GetByIdAsync(id);

        if (plan == null)
            return false;

        if (await _repository.HasClientesAsync(id))
            throw new InvalidOperationException("No se puede eliminar un plan que tiene clientes.");

        await _repository.DeleteAsync(plan);

        return true;
    }

    private static void Validate(PlanInternetDto dto)
    {
        if (dto == null)
            throw new ArgumentException("Los datos del plan son obligatorios.");

        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre del plan es obligatorio.");

        if (dto.Nombre.Length > 100)
            throw new ArgumentException("El nombre no puede superar los 100 caracteres.");

        if (dto.VelocidadMbps <= 0)
            throw new ArgumentException("La velocidad debe ser mayor que cero.");

        if (dto.PrecioMensual <= 0)
            throw new ArgumentException("El precio debe ser mayor que cero.");
    }
}
