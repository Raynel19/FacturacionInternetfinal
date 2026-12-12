namespace FacturacionInternet.Application.Dtos
{
    public class PagoDTO
    {
        public int Id { get; set; }
        public int FacturaId { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
    }
}