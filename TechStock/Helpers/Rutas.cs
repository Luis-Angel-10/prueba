namespace TechStock.Helpers;

/// <summary>Nombres de las rutas de navegación de Shell.</summary>
public static class Rutas
{
    // Secciones del menú (AppShell.xaml)
    public const string Inicio = "inicio";
    public const string Productos = "productos";
    public const string Categorias = "categorias";
    public const string Reportes = "reportes";
    public const string Procesamiento = "procesamiento";

    // Páginas a las que se navega con parámetros (registradas en AppShell.xaml.cs)
    public const string ProductoDetalle = "productodetalle";
    public const string ProductoFormulario = "productoformulario";

    // Nombre del parámetro que se envía entre páginas
    public const string ParametroId = "id";
}
