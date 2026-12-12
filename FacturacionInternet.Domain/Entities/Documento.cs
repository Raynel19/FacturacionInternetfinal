namespace FacturacionInternet.Domain.Entities
{
    public abstract class Documento
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public abstract decimal CalcularTotal();
    }
}