using FacturacionInternet.Domain.Exceptions;

namespace FacturacionInternet.Domain.Common;

/// <summary>Validaciones reutilizables para las entidades.</summary>
public static class Guard
{
    public static void NoVacio(string? valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DominioException($"El campo '{campo}' es obligatorio.");
    }

    public static void Mayor(decimal valor, decimal minimo, string campo)
    {
        if (valor <= minimo)
            throw new DominioException($"El campo '{campo}' debe ser mayor que {minimo}.");
    }

    public static void Rango(int valor, int min, int max, string campo)
    {
        if (valor < min || valor > max)
            throw new DominioException($"El campo '{campo}' debe estar entre {min} y {max}.");
    }
}
