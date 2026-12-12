using System.ComponentModel.DataAnnotations;
using FacturacionInternet.Domain.Enums;

namespace FacturacionInternet.Application.DTOs;

// ---------- Entrada (lo que envía el frontend) ----------

public class ClienteGuardarDto
{
    [Required, StringLength(80)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Apellido { get; set; } = string.Empty;
    [Required, StringLength(14)] public string Cedula { get; set; } = string.Empty;
    [Required, StringLength(200)] public string Direccion { get; set; } = string.Empty;
    [StringLength(20)] public string? Telefono { get; set; }
    [StringLength(120)] public string? Email { get; set; }
}

public class PlanGuardarDto
{
    /// <summary>"Residencial" o "Empresarial" (solo se usa al crear).</summary>
    [Required] public string Tipo { get; set; } = "Residencial";
    [Required, StringLength(80)] public string Nombre { get; set; } = string.Empty;
    [Range(1, 10000)] public int VelocidadMbps { get; set; }
    [Range(0.01, 1000000)] public decimal PrecioBase { get; set; }
    public decimal? CargoIpFija { get; set; }
    public int? SlaHoras { get; set; }
}

public class ContratoCrearDto
{
    [Range(1, int.MaxValue)] public int ClienteId { get; set; }
    [Range(1, int.MaxValue)] public int PlanId { get; set; }
    public DateTime? FechaInicio { get; set; }
    [Range(1, 28)] public int DiaCorte { get; set; } = 1;
    [Required, StringLength(200)] public string DireccionInstalacion { get; set; } = string.Empty;
}

public class PagoCrearDto
{
    [Range(1, int.MaxValue)] public int FacturaId { get; set; }
    [Range(0.01, 100000000)] public decimal Monto { get; set; }
    public MetodoPago Metodo { get; set; } = MetodoPago.Efectivo;
    [StringLength(60)] public string? Referencia { get; set; }
    [StringLength(4)] public string? UltimosDigitos { get; set; }
    [StringLength(60)] public string? Banco { get; set; }
}

// ---------- Salida (lo que recibe el frontend) ----------

public record ClienteDto(int Id, string Nombre, string Apellido, string NombreCompleto, string Cedula,
    string Telefono, string Email, string Direccion, string Estado);

public record PlanDto(int Id, string Nombre, string Tipo, int VelocidadMbps, decimal PrecioBase,
    decimal PrecioMensual, decimal? CargoIpFija, int? SlaHoras);

public record ContratoDto(int Id, int ClienteId, string Cliente, int PlanId, string Plan, decimal PrecioMensual,
    DateTime FechaInicio, int DiaCorte, string DireccionInstalacion, string Estado);

public record FacturaDto(int Id, string Numero, int ContratoId, string Cliente, string Plan, string Periodo,
    DateTime FechaEmision, DateTime FechaVencimiento, decimal Subtotal, decimal Itbis, decimal Mora,
    decimal Total, decimal MontoPagado, decimal Balance, string Estado);

public record PagoDto(int Id, int FacturaId, string FacturaNumero, string Cliente, decimal Monto,
    decimal Comision, decimal MontoNeto, string Metodo, DateTime FechaPago, string Referencia);

public record GenerarFacturasResultadoDto(int Generadas, int Omitidas);

public record DashboardDto(int ClientesActivos, int ContratosActivos, int FacturasPendientes,
    int FacturasVencidas, decimal MontoPorCobrar, decimal CobradoEsteMes);
