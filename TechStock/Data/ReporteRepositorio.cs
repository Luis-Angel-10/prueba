using MySqlConnector;
using TechStock.Models;

namespace TechStock.Data;

/// <summary>
/// Consultas JOIN que alimentan la página Reportes.
/// El texto SQL es público para mostrarlo en pantalla durante la demostración.
/// </summary>
public class ReporteRepositorio
{
    private readonly BaseDatos _bd;

    public ReporteRepositorio(BaseDatos baseDatos)
    {
        _bd = baseDatos;
    }

    /// <summary>Reporte 1: productos con el nombre de su categoría (INNER JOIN).</summary>
    public const string SqlProductosConCategoria = """
        SELECT p.id, p.nombre AS producto, p.tipo, c.nombre AS categoria,
               p.precio, p.existencias, p.precio * p.existencias AS valor_inventario
        FROM productos p
        INNER JOIN categorias c ON c.id = p.categoria_id
        ORDER BY c.nombre, p.nombre
        """;

    /// <summary>Reporte 2: inventario agrupado por categoría (LEFT JOIN + GROUP BY).</summary>
    public const string SqlResumenPorCategoria = """
        SELECT c.id, c.nombre AS categoria,
               COUNT(p.id) AS total_productos,
               COALESCE(SUM(p.existencias), 0) AS total_existencias,
               COALESCE(SUM(p.precio * p.existencias), 0) AS valor_inventario,
               COALESCE(AVG(p.precio), 0) AS precio_promedio
        FROM categorias c
        LEFT JOIN productos p ON p.categoria_id = c.id
        GROUP BY c.id, c.nombre
        ORDER BY valor_inventario DESC
        """;

    public Task<List<ProductoCategoriaReporte>> ObtenerProductosConCategoriaAsync() =>
        _bd.ConsultarAsync(SqlProductosConCategoria, MapearProductoCategoria);

    public Task<List<ResumenCategoriaReporte>> ObtenerResumenPorCategoriaAsync() =>
        _bd.ConsultarAsync(SqlResumenPorCategoria, MapearResumen);

    private static ProductoCategoriaReporte MapearProductoCategoria(MySqlDataReader lector) => new()
    {
        Id = lector.GetInt32("id"),
        Producto = lector.GetString("producto"),
        Tipo = ProductoFactory.NombreDesdeCodigo(lector.GetString("tipo")),
        Categoria = lector.GetString("categoria"),
        Precio = lector.GetDecimal("precio"),
        Existencias = lector.GetInt32("existencias"),
        ValorInventario = lector.GetDecimal("valor_inventario")
    };

    private static ResumenCategoriaReporte MapearResumen(MySqlDataReader lector) => new()
    {
        CategoriaId = lector.GetInt32("id"),
        Categoria = lector.GetString("categoria"),
        TotalProductos = Convert.ToInt32(lector.GetValue(lector.GetOrdinal("total_productos"))),
        TotalExistencias = Convert.ToInt32(lector.GetValue(lector.GetOrdinal("total_existencias"))),
        ValorInventario = Convert.ToDecimal(lector.GetValue(lector.GetOrdinal("valor_inventario"))),
        PrecioPromedio = decimal.Round(Convert.ToDecimal(lector.GetValue(lector.GetOrdinal("precio_promedio"))), 2)
    };
}
