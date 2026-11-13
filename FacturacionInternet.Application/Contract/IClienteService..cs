using FacturacionInternet.Infrastructure.Models;

namespace FacturacionInternet.Application.Contract;

public interface IClienteService
{
    Task<List<ClienteDto>> GetAllAsync();
    Task<ClienteDto?> GetByIdAsync(int id);
    Task<ClienteDto?> GetByCedulaAsync(string cedula);
    Task<ClienteDto> CreateAsync(ClienteDto dto);
    Task<bool> UpdateAsync(int id, ClienteDto dto);
    Task<bool> DeleteAsync(int id);
}