using System.Globalization;

namespace TechStock;

public partial class App : Application
{
    public App()
    {
        // Formato de moneda y números de México ($1,299.00) en toda la aplicación,
        // incluidos los hilos de trabajo.
        var cultura = new CultureInfo("es-MX");
        CultureInfo.DefaultThreadCurrentCulture = cultura;
        CultureInfo.DefaultThreadCurrentUICulture = cultura;
        CultureInfo.CurrentCulture = cultura;
        CultureInfo.CurrentUICulture = cultura;

        InitializeComponent();

        // La paleta está diseñada para tema claro.
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new AppShell())
        {
            Title = "TechStock",
            MinimumWidth = 420,
            MinimumHeight = 600
        };
}
