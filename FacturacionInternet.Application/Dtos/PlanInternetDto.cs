namespace FacturacionInternet.Application.Dtos
{
    public class PlanInternetDto
    {
        public int Id { get; set; }

        public string NombrePlan { get; set; } = string.Empty;

        public int Velocidad { get; set; }

        public decimal PrecioMensual { get; set; }
    }

}