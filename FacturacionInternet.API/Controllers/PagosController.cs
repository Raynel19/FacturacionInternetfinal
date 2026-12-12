using FacturacionInternet.Application.DTOs;
using FacturacionInternet.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionInternet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagosController : ControllerBase
{
    private readonly IPagoServicio _servicio;

    public PagosController(IPagoServicio servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<PagoDto>>> Listar(CancellationToken ct) =>
        Ok(await _servicio.ListarAsync(ct));

    [HttpPost]
    public async Task<ActionResult<PagoDto>> Registrar(PagoCrearDto dto, CancellationToken ct)
    {
        var creado = await _servicio.RegistrarAsync(dto, ct);
        return Created($"api/pagos/{creado.Id}", creado);
    }
}
