using System.ComponentModel;
using System.Runtime.CompilerServices;
using TechStock.Helpers;
using TechStock.Services;

namespace TechStock.ViewModels;

/// <summary>
/// Base de todos los ViewModels: notificación de cambios (INotifyPropertyChanged)
/// para el Data Binding y manejo común del estado "ocupado" y de los errores.
/// </summary>
public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool _estaOcupado;
    private string _titulo = string.Empty;

    protected BaseViewModel(DialogoService dialogos)
    {
        Dialogos = dialogos;
    }

    protected DialogoService Dialogos { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool EstaOcupado
    {
        get => _estaOcupado;
        set
        {
            if (EstablecerPropiedad(ref _estaOcupado, value))
                OnPropertyChanged(nameof(NoEstaOcupado));
        }
    }

    public bool NoEstaOcupado => !EstaOcupado;

    public string Titulo
    {
        get => _titulo;
        set => EstablecerPropiedad(ref _titulo, value);
    }

    /// <summary>
    /// MÉTODO GENÉRICO: asigna el campo y avisa a la interfaz solo si el valor cambió.
    /// Se usa con bool, string, int, decimal, double y tipos del modelo.
    /// </summary>
    protected bool EstablecerPropiedad<T>(ref T campo, T valor, [CallerMemberName] string? propiedad = null)
    {
        if (EqualityComparer<T>.Default.Equals(campo, valor))
            return false;

        campo = valor;
        OnPropertyChanged(propiedad);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propiedad = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));

    /// <summary>
    /// Ejecuta una operación asíncrona mostrando el indicador de carga y un mensaje
    /// amigable si ocurre un error. Devuelve true si terminó correctamente.
    /// </summary>
    protected async Task<bool> EjecutarAsync(Func<Task> operacion)
    {
        if (EstaOcupado)
            return false;

        try
        {
            EstaOcupado = true;
            await operacion();
            return true;
        }
        catch (Exception ex)
        {
            await Dialogos.MostrarErrorAsync(MensajesError.Traducir(ex));
            return false;
        }
        finally
        {
            EstaOcupado = false;
        }
    }
}
