using FacturacionInternet.Infrastructure.Models;

namespace FacturacionInternet.Application.Contract;

public interface IPlanInternetService
{
    Task<List<PlanInternetDto>> GetAllAsync();
    Task<PlanInternetDto?> GetByIdAsync(int id);
    Task<PlanInternetDto> CreateAsync(PlanInternetDto dto);
    Task<bool> UpdateAsync(int id, PlanInternetDto dto);
    Task<bool> DeleteAsync(int id);
}