using System.Collections.ObjectModel;
using TechStock.Data;
using TechStock.Helpers;
using TechStock.Models;
using TechStock.Services;

namespace TechStock.ViewModels;

/// <summary>
/// Detalle de un producto. Recibe el parámetro "id" mediante IQueryAttributable (navegación Shell).
/// También demuestra la interfaz IInventariable al registrar entradas y salidas.
/// </summary>
public class ProductoDetalleViewModel : BaseViewModel, IQueryAttributable
{
    private readonly ProductoRepositorio _productos;
    private readonly MovimientoRepositorio _movimientos;
    private readonly NavegacionService _navegacion;

    private int _productoId;
    private bool _paginaMostrada;
    private ElementoInventario? _producto;
    private string _cantidadMovimiento = string.Empty;
    private string _motivoMovimiento = string.Empty;

    public ProductoDetalleViewModel(ProductoRepositorio productos, MovimientoRepositorio movimientos,
        NavegacionService navegacion, DialogoService dialogos) : base(dialogos)
    {
        _productos = productos;
        _movimientos = movimientos;
        _navegacion = navegacion;
        Titulo = "Detalle del producto";

        EditarCommand = new Command(async () => await EditarAsync());
        EliminarCommand = new Command(async () => await EliminarAsync());
        RegistrarEntradaCommand = new Command(async () => await RegistrarMovimientoAsync(MovimientoInventario.Entrada));
        RegistrarSalidaCommand = new Command(async () => await RegistrarMovimientoAsync(MovimientoInventario.Salida));
    }

    public ObservableCollection<MovimientoInventario> Movimientos { get; } = [];

    public ElementoInventario? Producto
    {
        get => _producto;
        set
        {
            if (EstablecerPropiedad(ref _producto, value))
                OnPropertyChanged(nameof(HayProducto));
        }
    }

    public bool HayProducto => Producto is not null;

    public string CantidadMovimiento { get => _cantidadMovimiento; set => EstablecerPropiedad(ref _cantidadMovimiento, value); }
    public string MotivoMovimiento { get => _motivoMovimiento; set => EstablecerPropiedad(ref _motivoMovimiento, value); }

    public Command EditarCommand { get; }
    public Command EliminarCommand { get; }
    public Command RegistrarEntradaCommand { get; }
    public Command RegistrarSalidaCommand { get; }

    /// <summary>Recibe los parámetros enviados por Shell.GoToAsync.</summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(Rutas.ParametroId, out var valor))
        {
            _productoId = Convert.ToInt32(valor);
            _ = CargarAsync();
        }
    }

    /// <summary>Al volver de la página de edición se recargan los datos.</summary>
    public async Task AlAparecerAsync()
    {
        if (_paginaMostrada && _productoId > 0)
            await CargarAsync();
        _paginaMostrada = true;
    }

    public Task CargarAsync() => EjecutarAsync(async () =>
    {
        var producto = await _productos.ObtenerPorIdAsync(_productoId)
            ?? throw new InvalidOperationException("El producto ya no existe en la base de datos.");

        Producto = producto;
        Titulo = producto.Nombre;
        Movimientos.ReemplazarCon(await _movimientos.ObtenerPorProductoAsync(_productoId));
    });

    private Task EditarAsync() =>
        _navegacion.IrAAsync(Rutas.ProductoFormulario, new Dictionary<string, object> { [Rutas.ParametroId] = _productoId });

    private async Task EliminarAsync()
    {
        if (Producto is null)
            return;

        var confirmar = await Dialogos.ConfirmarAsync("Eliminar producto",
            $"¿Desea eliminar \"{Producto.Nombre}\" y su historial de movimientos?", "Eliminar", "Cancelar");
        if (!confirmar)
            return;

        var nombre = Producto.Nombre;
        var correcto = await EjecutarAsync(() => _productos.EliminarAsync(_productoId));
        if (correcto)
        {
            await Dialogos.MostrarMensajeAsync("Producto eliminado", $"\"{nombre}\" se eliminó de MySQL.");
            await _navegacion.RegresarAsync();
        }
    }

    private async Task RegistrarMovimientoAsync(string tipo)
    {
        if (Producto is null)
            return;

        if (!ConversorTexto.IntentarEntero(CantidadMovimiento, out var cantidad) || cantidad <= 0)
        {
            await Dialogos.MostrarErrorAsync("Escriba una cantidad entera mayor que cero.");
            return;
        }

        try
        {
            // Métodos de la interfaz IInventariable: validan la regla de negocio
            // (por ejemplo, no permitir una salida mayor que las existencias).
            if (tipo == MovimientoInventario.Entrada)
                Producto.RegistrarEntrada(cantidad);
            else
                Producto.RegistrarSalida(cantidad);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            await Dialogos.MostrarErrorAsync(ex.Message);
            return;
        }

        var movimiento = new MovimientoInventario
        {
            ProductoId = _productoId,
            Tipo = tipo,
            Cantidad = cantidad,
            Motivo = string.IsNullOrWhiteSpace(MotivoMovimiento)
                ? (tipo == MovimientoInventario.Entrada ? "Entrada de mercancía" : "Venta")
                : MotivoMovimiento
        };

        var correcto = await EjecutarAsync(() => _movimientos.GuardarAsync(movimiento));

        // Siempre se recarga desde MySQL para mostrar el valor real guardado.
        await CargarAsync();

        if (correcto)
        {
            CantidadMovimiento = string.Empty;
            MotivoMovimiento = string.Empty;
            await Dialogos.MostrarMensajeAsync("Movimiento registrado",
                $"{movimiento.Describir()}. Existencias actuales: {Producto?.Existencias}.");
        }
    }
}
