namespace TechStock.Services;

/// <summary>
/// Muestra mensajes y confirmaciones. Los ViewModels lo usan en lugar de
/// llamar directamente a la página, así no dependen de la interfaz.
/// </summary>
public class DialogoService
{
    private static Page PaginaActual =>
        Shell.Current?.CurrentPage
        ?? Application.Current?.Windows.FirstOrDefault()?.Page
        ?? throw new InvalidOperationException("No hay una página activa para mostrar el mensaje.");

    public Task MostrarMensajeAsync(string titulo, string mensaje) =>
        MainThread.InvokeOnMainThreadAsync(() => PaginaActual.DisplayAlertAsync(titulo, mensaje, "Aceptar"));

    public Task MostrarErrorAsync(string mensaje) => MostrarMensajeAsync("Atención", mensaje);

    public Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar = "Sí", string cancelar = "No") =>
        MainThread.InvokeOnMainThreadAsync(() => PaginaActual.DisplayAlertAsync(titulo, mensaje, aceptar, cancelar));
}
