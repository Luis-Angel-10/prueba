using TechStock.Interfaces;

namespace TechStock.Helpers;

/// <summary>
/// Utilidades de validación compartidas por ViewModels y repositorios.
/// </summary>
public static class ValidadorHelper
{
    /// <summary>
    /// MÉTODO GENÉRICO con restricción: acepta cualquier tipo que implemente IValidable.
    /// Se usa con Categoria (CategoriasViewModel), ElementoInventario (ProductoFormularioViewModel)
    /// y MovimientoInventario (a través de RepositorioBase&lt;T&gt;).
    /// </summary>
    public static IReadOnlyList<string> ObtenerErrores<T>(T entidad) where T : IValidable
    {
        if (entidad is null)
            return ["No hay datos para validar."];
        return entidad.Validar();
    }

    /// <summary>Lanza una excepción si la entidad no es válida (última defensa antes de MySQL).</summary>
    public static void AsegurarValido<T>(T entidad) where T : IValidable
    {
        var errores = ObtenerErrores(entidad);
        if (errores.Count > 0)
            throw new ArgumentException(Unir(errores));
    }

    /// <summary>
    /// Ejecuta una asignación a una propiedad con validación y guarda el mensaje si falla.
    /// Permite mostrar todos los errores del formulario a la vez.
    /// </summary>
    public static void IntentarAsignar(Action asignacion, List<string> errores)
    {
        try
        {
            asignacion();
        }
        catch (ArgumentException ex)
        {
            errores.Add(ex.Message);
        }
    }

    public static string Unir(IEnumerable<string> errores) =>
        string.Join(Environment.NewLine, errores.Distinct().Select(e => $"• {e}"));
}
