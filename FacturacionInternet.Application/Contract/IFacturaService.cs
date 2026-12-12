using FacturacionInternet.Infrastructure.Models;

namespace FacturacionInternet.Application.Contract;

public interface IFacturaService
{
    Task<List<FacturaDto>> GetAllAsync();
    Task<FacturaDto?> GetByIdAsync(int id);
    Task<List<FacturaDto>> GetByClienteAsync(int clienteId);
    Task<FacturaDto> CreateAsync(FacturaDto dto);
    Task<bool> UpdateAsync(int id, FacturaDto dto);
    Task<bool> DeleteAsync(int id);
}