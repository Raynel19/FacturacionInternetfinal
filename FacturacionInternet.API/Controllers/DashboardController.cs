using FacturacionInternet.Application.DTOs;
using FacturacionInternet.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionInternet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardServicio _servicio;

    public DashboardController(IDashboardServicio servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Obtener(CancellationToken ct) =>
        Ok(await _servicio.ObtenerAsync(ct));
}
