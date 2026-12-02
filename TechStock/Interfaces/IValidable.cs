namespace TechStock.Interfaces;

/// <summary>
/// Contrato para las entidades que pueden revisar sus propias reglas de negocio
/// antes de guardarse en la base de datos.
/// </summary>
public interface IValidable
{
    /// <summary>Devuelve la lista de errores encontrados. Vacía si el objeto es válido.</summary>
    IReadOnlyList<string> Validar();

    /// <summary>Indica si el objeto no tiene errores de validación.</summary>
    bool EsValido { get; }
}
