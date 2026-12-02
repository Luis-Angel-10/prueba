using System.Collections.ObjectModel;
using TechStock.Data;
using TechStock.Helpers;
using TechStock.Models;
using TechStock.Services;

namespace TechStock.ViewModels;

/// <summary>Muestra los resultados de las consultas JOIN ejecutadas en MySQL.</summary>
public class ReportesViewModel : BaseViewModel
{
    private readonly ReporteRepositorio _reportes;
    private readonly MovimientoRepositorio _movimientos;

    private int _reporteActivo = 1;
    private string _resumenReporte = string.Empty;

    public ReportesViewModel(ReporteRepositorio reportes, MovimientoRepositorio movimientos, DialogoService dialogos)
        : base(dialogos)
    {
        _reportes = reportes;
        _movimientos = movimientos;
        Titulo = "Reportes";

        CargarCommand = new Command(async () => await CargarAsync());
        SeleccionarReporteCommand = new Command<string>(numero => SeleccionarReporte(int.Parse(numero)));
    }

    public ObservableCollection<ProductoCategoriaReporte> ProductosConCategoria { get; } = [];
    public ObservableCollection<ResumenCategoriaReporte> ResumenPorCategoria { get; } = [];
    public ObservableCollection<MovimientoInventario> MovimientosDetallados { get; } = [];

    public bool MostrarReporte1 => _reporteActivo == 1;
    public bool MostrarReporte2 => _reporteActivo == 2;
    public bool MostrarReporte3 => _reporteActivo == 3;

    public string DescripcionReporte => _reporteActivo switch
    {
        1 => "Reporte 1 · INNER JOIN productos ⟶ categorias: cada producto con el nombre de su categoría.",
        2 => "Reporte 2 · LEFT JOIN + GROUP BY: inventario agrupado por categoría (incluye categorías vacías).",
        _ => "Reporte 3 · JOIN de tres tablas: movimientos con su producto y categoría."
    };

    public string SqlReporte => _reporteActivo switch
    {
        1 => ReporteRepositorio.SqlProductosConCategoria,
        2 => ReporteRepositorio.SqlResumenPorCategoria,
        _ => MovimientoRepositorio.ConsultaDetallada + "\nORDER BY m.fecha DESC, m.id DESC"
    };

    public string ResumenReporte { get => _resumenReporte; set => EstablecerPropiedad(ref _resumenReporte, value); }

    public Command CargarCommand { get; }
    public Command<string> SeleccionarReporteCommand { get; }

    public Task CargarAsync() => EjecutarAsync(async () =>
    {
        // Las tres consultas se lanzan en paralelo y se esperan juntas.
        var tareaProductos = _reportes.ObtenerProductosConCategoriaAsync();
        var tareaResumen = _reportes.ObtenerResumenPorCategoriaAsync();
        var tareaMovimientos = _movimientos.ObtenerTodosAsync();
        await Task.WhenAll(tareaProductos, tareaResumen, tareaMovimientos);

        ProductosConCategoria.ReemplazarCon(tareaProductos.Result);
        ResumenPorCategoria.ReemplazarCon(tareaResumen.Result);
        MovimientosDetallados.ReemplazarCon(tareaMovimientos.Result);
        ActualizarResumen();
    });

    private void SeleccionarReporte(int numero)
    {
        _reporteActivo = numero;
        OnPropertyChanged(nameof(MostrarReporte1));
        OnPropertyChanged(nameof(MostrarReporte2));
        OnPropertyChanged(nameof(MostrarReporte3));
        OnPropertyChanged(nameof(DescripcionReporte));
        OnPropertyChanged(nameof(SqlReporte));
        ActualizarResumen();
    }

    private void ActualizarResumen()
    {
        ResumenReporte = _reporteActivo switch
        {
            1 => $"{ProductosConCategoria.Count} filas · Valor total: {ProductosConCategoria.Sum(r => r.ValorInventario):C}",
            2 => $"{ResumenPorCategoria.Count} categorías · {ResumenPorCategoria.Sum(r => r.TotalProductos)} productos",
            _ => $"{MovimientosDetallados.Count} movimientos registrados"
        };
    }
}
