namespace FacturacionInternet.Domain.Exceptions;

/// <summary>Se lanza cuando se viola una regla de negocio.</summary>
public class DominioException : Exception
{
    public DominioException(string mensaje) : base(mensaje) { }
}

/// <summary>Se lanza cuando un registro solicitado no existe.</summary>
public class NoEncontradoException : Exception
{
    public NoEncontradoException(string entidad, object id)
        : base($"{entidad} con id {id} no existe.") { }
}
