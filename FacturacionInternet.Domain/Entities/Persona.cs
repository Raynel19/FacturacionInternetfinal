using FacturacionInternet.Domain.Common;

namespace FacturacionInternet.Domain.Entities;

/// <summary>Clase abstracta con los datos comunes de una persona.</summary>
public abstract class Persona : EntidadBase
{
    public string Nombre { get; protected set; } = string.Empty;
    public string Apellido { get; protected set; } = string.Empty;
    public string Cedula { get; protected set; } = string.Empty;
    public string Telefono { get; protected set; } = string.Empty;
    public string Email { get; protected set; } = string.Empty;

    public string NombreCompleto => $"{Nombre} {Apellido}";

    protected Persona() { }

    protected Persona(string nombre, string apellido, string cedula, string telefono, string email)
    {
        Nombre = (nombre ?? string.Empty).Trim();
        Apellido = (apellido ?? string.Empty).Trim();
        Cedula = LimpiarCedula(cedula);
        Telefono = (telefono ?? string.Empty).Trim();
        Email = (email ?? string.Empty).Trim();
    }

    /// <summary>Quita guiones y espacios de la cédula (000-0000000-0 → 00000000000).</summary>
    public static string LimpiarCedula(string? cedula) =>
        (cedula ?? string.Empty).Replace("-", "").Replace(" ", "").Trim();

    /// <summary>Método abstracto: cada tipo de persona resume su información a su manera.</summary>
    public abstract string ObtenerResumen();

    protected void ValidarDatosPersona()
    {
        Guard.NoVacio(Nombre, "Nombre");
        Guard.NoVacio(Apellido, "Apellido");
        if (Cedula.Length != 11 || !Cedula.All(char.IsDigit))
            throw new Exceptions.DominioException("La cédula debe tener 11 dígitos.");
        if (Email.Length > 0 && !Email.Contains('@'))
            throw new Exceptions.DominioException("El correo electrónico no es válido.");
    }
}
