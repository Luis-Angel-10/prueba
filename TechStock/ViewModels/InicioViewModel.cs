using System.Collections.ObjectModel;
using TechStock.Data;
using TechStock.Helpers;
using TechStock.Models;
using TechStock.Services;

namespace TechStock.ViewModels;

public class InicioViewModel : BaseViewModel
{
    private readonly ProductoRepositorio _productos;
    private readonly CategoriaRepositorio _categorias;
    private readonly BaseDatos _baseDatos;
    private readonly NavegacionService _navegacion;

    private int _totalProductos;
    private int _totalCategorias;
    private int _totalExistencias;
    private decimal _valorInventario;
    private string _estadoConexion = "Conectando con MySQL...";
    private bool _conectado;

    public InicioViewModel(ProductoRepositorio productos, CategoriaRepositorio categorias, BaseDatos baseDatos,
        NavegacionService navegacion, DialogoService dialogos) : base(dialogos)
    {
        _productos = productos;
        _categorias = categorias;
        _baseDatos = baseDatos;
        _navegacion = navegacion;
        Titulo = "Inicio";

        CargarCommand = new Command(async () => await CargarAsync());
        IrACommand = new Command<string>(async ruta => await _navegacion.IrASeccionAsync(ruta));
        NuevoProductoCommand = new Command(async () => await _navegacion.IrAAsync(Rutas.ProductoFormulario));
    }

    public ObservableCollection<ElementoInventario> ProductosBajoStock { get; } = [];

    public int TotalProductos { get => _totalProductos; set => EstablecerPropiedad(ref _totalProductos, value); }
    public int TotalCategorias { get => _totalCategorias; set => EstablecerPropiedad(ref _totalCategorias, value); }
    public int TotalExistencias { get => _totalExistencias; set => EstablecerPropiedad(ref _totalExistencias, value); }
    public decimal ValorInventario { get => _valorInventario; set => EstablecerPropiedad(ref _valorInventario, value); }
    public string EstadoConexion { get => _estadoConexion; set => EstablecerPropiedad(ref _estadoConexion, value); }
    public bool Conectado { get => _conectado; set => EstablecerPropiedad(ref _conectado, value); }

    public Command CargarCommand { get; }
    public Command<string> IrACommand { get; }
    public Command NuevoProductoCommand { get; }

    public async Task CargarAsync()
    {
        var correcto = await EjecutarAsync(async () =>
        {
            var version = await _baseDatos.ObtenerVersionServidorAsync();
            var productos = await _productos.ObtenerTodosAsync();
            TotalCategorias = await _categorias.ContarAsync();

            TotalProductos = productos.Count;
            TotalExistencias = productos.Sum(p => p.Existencias);

            // Polimorfismo: cada producto calcula su valor con su propia implementación.
            ValorInventario = productos.Sum(p => p.CalcularValorInventario());

            ProductosBajoStock.ReemplazarCon(productos
                .Where(p => p.RequiereReabastecimiento)
                .OrderBy(p => p.Existencias));

            EstadoConexion = $"Conectado a MySQL {version} · base de datos techstock";
            Conectado = true;
        });

        if (!correcto)
        {
            Conectado = false;
            EstadoConexion = "Sin conexión con MySQL";
        }
    }
}
