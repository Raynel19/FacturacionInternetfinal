namespace FacturacionInternet_final.Models;

public class PlanInternet
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public int VelocidadMbps { get; set; }
    public decimal PrecioMensual { get; set; }
}

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public int PlanInternetId { get; set; }
}

public class Factura
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public decimal Monto { get; set; }
    public DateTime FechaEmision { get; set; } = DateTime.Today;
    public DateTime FechaVencimiento { get; set; } = DateTime.Today.AddDays(15);
    public string Estado { get; set; } = "Pendiente";
}

public class Pago
{
    public int Id { get; set; }
    public int FacturaId { get; set; }
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Today;
    public string Metodo { get; set; } = "Efectivo";
}