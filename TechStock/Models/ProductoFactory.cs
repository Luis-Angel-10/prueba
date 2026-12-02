namespace TechStock.Models;

/// <summary>
/// Crea la clase derivada correcta a partir del código guardado en productos.tipo.
/// Devuelve siempre el tipo base ElementoInventario (polimorfismo).
/// </summary>
public static class ProductoFactory
{
    /// <summary>Tipos disponibles para el formulario: (código, nombre visible).</summary>
    public static IReadOnlyList<(string Codigo, string Nombre)> Tipos { get; } =
    [
        (ProductoElectronico.Codigo, "Electrónico"),
        (Accesorio.Codigo, "Accesorio"),
        (Componente.Codigo, "Componente")
    ];

    public static ElementoInventario Crear(string codigoTipo) => codigoTipo switch
    {
        ProductoElectronico.Codigo => new ProductoElectronico(),
        Accesorio.Codigo => new Accesorio(),
        Componente.Codigo => new Componente(),
        _ => throw new ArgumentException($"Tipo de producto desconocido: {codigoTipo}")
    };

    public static string CodigoDesdeNombre(string nombre) =>
        Tipos.First(t => t.Nombre == nombre).Codigo;

    public static string NombreDesdeCodigo(string codigo) =>
        Tipos.First(t => t.Codigo == codigo).Nombre;
}
