namespace TechStock.Services;

/// <summary>Navegación con Shell, incluido el envío de parámetros entre páginas.</summary>
public class NavegacionService
{
    /// <summary>Navega a una ruta enviando parámetros (los recibe IQueryAttributable).</summary>
    public Task IrAAsync(string ruta, IDictionary<string, object>? parametros = null) =>
        parametros is null
            ? Shell.Current.GoToAsync(ruta)
            : Shell.Current.GoToAsync(ruta, parametros);

    /// <summary>Cambia a una sección principal del menú (ruta absoluta "//ruta").</summary>
    public Task IrASeccionAsync(string ruta) => Shell.Current.GoToAsync($"//{ruta}");

    public Task RegresarAsync() => Shell.Current.GoToAsync("..");
}
