using TechStock.Helpers;
using TechStock.Views;

namespace TechStock;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Páginas que no están en el menú: se abren con GoToAsync enviando parámetros.
        Routing.RegisterRoute(Rutas.ProductoDetalle, typeof(ProductoDetallePage));
        Routing.RegisterRoute(Rutas.ProductoFormulario, typeof(ProductoFormularioPage));
    }
}
