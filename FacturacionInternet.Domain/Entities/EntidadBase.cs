namespace FacturacionInternet.Domain.Entities;

/// <summary>Clase abstracta base de todas las entidades persistentes.</summary>
public abstract class EntidadBase
{
    public int Id { get; protected set; }
    public DateTime FechaCreacion { get; protected set; } = DateTime.UtcNow;
    public bool Activo { get; protected set; } = true;

    /// <summary>Cada entidad define sus propias reglas de validación.</summary>
    public abstract void Validar();

    public void Activar() => Activo = true;
    public void Desactivar() => Activo = false;
}
