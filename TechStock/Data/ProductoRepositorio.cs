using MySqlConnector;
using TechStock.Models;

namespace TechStock.Data;

/// <summary>
/// CRUD de la tabla productos. Trabaja siempre con el tipo base ElementoInventario;
/// ProductoFactory crea la clase derivada según la columna "tipo".
/// </summary>
public class ProductoRepositorio : RepositorioBase<ElementoInventario>
{
    public ProductoRepositorio(BaseDatos baseDatos) : base(baseDatos)
    {
    }

    protected override string Tabla => "productos";

    // JOIN con categorias para obtener el nombre de la categoría de cada producto.
    protected override string ConsultaBase => """
        SELECT p.id, p.categoria_id, p.tipo, p.nombre, p.descripcion, p.precio, p.existencias,
               p.garantia_meses, p.compatibilidad, p.especificacion_tecnica, p.fecha_creacion,
               c.nombre AS nombre_categoria
        FROM productos p
        INNER JOIN categorias c ON c.id = p.categoria_id
        """;

    protected override string ColumnaId => "p.id";

    protected override string OrdenPredeterminado => "p.nombre";

    /// <summary>Busca por nombre del producto, nombre de la categoría o tipo.</summary>
    public Task<List<ElementoInventario>> BuscarAsync(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return ObtenerTodosAsync();

        return Bd.ConsultarAsync(
            $"{ConsultaBase} WHERE p.nombre LIKE @texto OR c.nombre LIKE @texto OR p.tipo LIKE @texto ORDER BY {OrdenPredeterminado}",
            Mapear,
            new MySqlParameter("@texto", $"%{texto.Trim()}%"));
    }

    protected override ElementoInventario Mapear(MySqlDataReader lector)
    {
        var producto = ProductoFactory.Crear(lector.GetString("tipo"));
        producto.Id = lector.GetInt32("id");
        producto.CategoriaId = lector.GetInt32("categoria_id");
        producto.NombreCategoria = lector.GetString("nombre_categoria");
        producto.Nombre = lector.GetString("nombre");
        producto.Descripcion = lector.TextoONulo("descripcion");
        producto.Precio = lector.GetDecimal("precio");
        producto.Existencias = lector.GetInt32("existencias");
        producto.FechaCreacion = lector.GetDateTime("fecha_creacion");

        // Cada clase derivada tiene su propio dato.
        switch (producto)
        {
            case ProductoElectronico electronico:
                electronico.GarantiaMeses = lector.EnteroONulo("garantia_meses") ?? 0;
                break;
            case Accesorio accesorio:
                var compatibilidad = lector.TextoONulo("compatibilidad");
                accesorio.Compatibilidad = compatibilidad.Length > 0 ? compatibilidad : "No especificada";
                break;
            case Componente componente:
                var especificacion = lector.TextoONulo("especificacion_tecnica");
                componente.EspecificacionTecnica = especificacion.Length > 0 ? especificacion : "No especificada";
                break;
        }
        return producto;
    }

    /// <summary>
    /// Inserta el producto y, si tiene existencias, registra la ENTRADA inicial
    /// en movimientos_inventario dentro de la misma transacción.
    /// </summary>
    protected override Task<int> InsertarAsync(ElementoInventario producto) =>
        Bd.EjecutarEnTransaccionAsync(async (conexion, transaccion) =>
        {
            await using var comando = BaseDatos.CrearComando(conexion, transaccion, """
                INSERT INTO productos
                    (categoria_id, tipo, nombre, descripcion, precio, existencias,
                     garantia_meses, compatibilidad, especificacion_tecnica)
                VALUES
                    (@categoria_id, @tipo, @nombre, @descripcion, @precio, @existencias,
                     @garantia_meses, @compatibilidad, @especificacion_tecnica);
                SELECT LAST_INSERT_ID();
                """, CrearParametros(producto));

            var nuevoId = BaseDatos.ConvertirEscalar<int>(await comando.ExecuteScalarAsync());

            if (producto.Existencias > 0)
            {
                var movimientoInicial = new MovimientoInventario
                {
                    ProductoId = nuevoId,
                    Tipo = MovimientoInventario.Entrada,
                    Cantidad = producto.Existencias,
                    Motivo = "Inventario inicial"
                };
                await MovimientoRepositorio.InsertarMovimientoAsync(conexion, transaccion, movimientoInicial);
            }
            return nuevoId;
        });

    /// <summary>
    /// Actualiza los datos del producto. Las existencias NO se modifican aquí:
    /// solo cambian mediante movimientos de inventario para conservar el historial.
    /// </summary>
    protected override async Task ActualizarAsync(ElementoInventario producto)
    {
        var parametros = CrearParametros(producto).Append(new MySqlParameter("@id", producto.Id)).ToArray();
        var filas = await Bd.EjecutarAsync("""
            UPDATE productos
            SET categoria_id = @categoria_id, tipo = @tipo, nombre = @nombre, descripcion = @descripcion,
                precio = @precio, garantia_meses = @garantia_meses, compatibilidad = @compatibilidad,
                especificacion_tecnica = @especificacion_tecnica
            WHERE id = @id
            """, parametros);

        if (filas == 0)
            throw new InvalidOperationException("El producto ya no existe en la base de datos.");
    }

    private static MySqlParameter[] CrearParametros(ElementoInventario producto) =>
    [
        new("@categoria_id", producto.CategoriaId),
        new("@tipo", producto.CodigoTipo),
        new("@nombre", producto.Nombre),
        new("@descripcion", BaseDatos.ValorONulo(producto.Descripcion)),
        new("@precio", producto.Precio),
        new("@existencias", producto.Existencias),
        // Solo la columna de la clase derivada lleva valor; las demás quedan en NULL.
        new("@garantia_meses", producto is ProductoElectronico e ? e.GarantiaMeses : DBNull.Value),
        new("@compatibilidad", producto is Accesorio a ? a.Compatibilidad : DBNull.Value),
        new("@especificacion_tecnica", producto is Componente c ? c.EspecificacionTecnica : DBNull.Value)
    ];
}
