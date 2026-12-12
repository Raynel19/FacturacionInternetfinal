using FacturacionInternet.Application.DTOs;
using FacturacionInternet.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionInternet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContratosController : ControllerBase
{
    private readonly IContratoServicio _servicio;

    public ContratosController(IContratoServicio servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<ContratoDto>>> Listar(CancellationToken ct) =>
        Ok(await _servicio.ListarAsync(ct));

    [HttpPost]
    public async Task<ActionResult<ContratoDto>> Crear(ContratoCrearDto dto, CancellationToken ct)
    {
        var creado = await _servicio.CrearAsync(dto, ct);
        return Created($"api/contratos/{creado.Id}", creado);
    }

    /// <summary>accion = suspender | reactivar | cancelar</summary>
    [HttpPut("{id:int}/{accion}")]
    public async Task<ActionResult<ContratoDto>> CambiarEstado(int id, string accion, CancellationToken ct) =>
        Ok(await _servicio.CambiarEstadoAsync(id, accion, ct));
}
