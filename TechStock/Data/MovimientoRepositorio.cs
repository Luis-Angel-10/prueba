using MySqlConnector;
using TechStock.Models;

namespace TechStock.Data;

/// <summary>
/// Movimientos de inventario. Registrar un movimiento actualiza las existencias del
/// producto y guarda el historial en una sola transacción.
/// </summary>
public class MovimientoRepositorio : RepositorioBase<MovimientoInventario>
{
    public MovimientoRepositorio(BaseDatos baseDatos) : base(baseDatos)
    {
    }

    protected override string Tabla => "movimientos_inventario";

    /// <summary>JOIN de tres tablas: movimientos_inventario → productos → categorias.</summary>
    public const string ConsultaDetallada = """
        SELECT m.id, m.producto_id, m.tipo, m.cantidad, m.motivo, m.fecha,
               p.nombre AS nombre_producto,
               c.nombre AS nombre_categoria
        FROM movimientos_inventario m
        INNER JOIN productos  p ON p.id = m.producto_id
        INNER JOIN categorias c ON c.id = p.categoria_id
        """;

    protected override string ConsultaBase => ConsultaDetallada;

    protected override string ColumnaId => "m.id";

    protected override string OrdenPredeterminado => "m.fecha DESC, m.id DESC";

    public Task<List<MovimientoInventario>> ObtenerPorProductoAsync(int productoId) =>
        Bd.ConsultarAsync(
            $"{ConsultaBase} WHERE m.producto_id = @producto_id ORDER BY {OrdenPredeterminado}",
            Mapear,
            new MySqlParameter("@producto_id", productoId));

    protected override MovimientoInventario Mapear(MySqlDataReader lector) => new()
    {
        Id = lector.GetInt32("id"),
        ProductoId = lector.GetInt32("producto_id"),
        Tipo = lector.GetString("tipo"),
        Cantidad = lector.GetInt32("cantidad"),
        Motivo = lector.TextoONulo("motivo"),
        Fecha = lector.GetDateTime("fecha"),
        NombreProducto = lector.GetString("nombre_producto"),
        NombreCategoria = lector.GetString("nombre_categoria")
    };

    /// <summary>
    /// Actualiza existencias y guarda el movimiento. La condición
    /// "existencias + variación >= 0" impide quedar en negativo aunque dos usuarios
    /// registren salidas al mismo tiempo.
    /// </summary>
    protected override Task<int> InsertarAsync(MovimientoInventario movimiento) =>
        Bd.EjecutarEnTransaccionAsync(async (conexion, transaccion) =>
        {
            await using var actualizar = BaseDatos.CrearComando(conexion, transaccion, """
                UPDATE productos
                SET existencias = existencias + @variacion
                WHERE id = @producto_id AND existencias + @variacion >= 0
                """,
                new MySqlParameter("@variacion", movimiento.Variacion),
                new MySqlParameter("@producto_id", movimiento.ProductoId));

            if (await actualizar.ExecuteNonQueryAsync() == 0)
                throw new InvalidOperationException("No hay existencias suficientes o el producto ya no existe.");

            return await InsertarMovimientoAsync(conexion, transaccion, movimiento);
        });

    /// <summary>El historial no se edita: un error se corrige con un movimiento contrario.</summary>
    protected override Task ActualizarAsync(MovimientoInventario movimiento) =>
        throw new InvalidOperationException(
            "Los movimientos de inventario no se modifican. Registre un movimiento contrario para corregirlo.");

    /// <summary>El historial no se borra individualmente (se borra junto con su producto).</summary>
    public override Task<bool> EliminarAsync(int id) =>
        throw new InvalidOperationException(
            "Los movimientos de inventario no se eliminan individualmente para conservar el historial.");

    /// <summary>Inserta un movimiento usando una transacción ya abierta.</summary>
    public static async Task<int> InsertarMovimientoAsync(MySqlConnection conexion, MySqlTransaction transaccion,
        MovimientoInventario movimiento)
    {
        await using var comando = BaseDatos.CrearComando(conexion, transaccion, """
            INSERT INTO movimientos_inventario (producto_id, tipo, cantidad, motivo)
            VALUES (@producto_id, @tipo, @cantidad, @motivo);
            SELECT LAST_INSERT_ID();
            """,
            new MySqlParameter("@producto_id", movimiento.ProductoId),
            new MySqlParameter("@tipo", movimiento.Tipo),
            new MySqlParameter("@cantidad", movimiento.Cantidad),
            new MySqlParameter("@motivo", BaseDatos.ValorONulo(movimiento.Motivo)));

        return BaseDatos.ConvertirEscalar<int>(await comando.ExecuteScalarAsync());
    }
}
