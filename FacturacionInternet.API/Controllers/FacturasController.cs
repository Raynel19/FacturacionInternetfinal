using FacturacionInternet.Application.DTOs;
using FacturacionInternet.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionInternet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FacturasController : ControllerBase
{
    private readonly IFacturaServicio _servicio;

    public FacturasController(IFacturaServicio servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<FacturaDto>>> Listar(CancellationToken ct) =>
        Ok(await _servicio.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FacturaDto>> Obtener(int id, CancellationToken ct) =>
        Ok(await _servicio.ObtenerAsync(id, ct));

    /// <summary>Genera las facturas del mes actual.</summary>
    [HttpPost("generar")]
    public async Task<ActionResult<GenerarFacturasResultadoDto>> Generar(CancellationToken ct) =>
        Ok(await _servicio.GenerarMensualAsync(ct));

    /// <summary>Genera las facturas de un período específico.</summary>
    [HttpPost("generar/{anio:int}/{mes:int}")]
    public async Task<ActionResult<GenerarFacturasResultadoDto>> Generar(int anio, int mes, CancellationToken ct) =>
        Ok(await _servicio.GenerarMensualAsync(anio, mes, ct));
}
