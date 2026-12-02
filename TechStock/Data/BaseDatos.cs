using MySqlConnector;
using TechStock.Helpers;

namespace TechStock.Data;

/// <summary>
/// Punto único de acceso a MySQL. Todas las operaciones son asíncronas
/// para que la interfaz nunca se congele mientras se espera al servidor.
/// </summary>
public class BaseDatos
{
    private readonly SemaphoreSlim _candadoConfiguracion = new(1, 1);
    private string? _cadenaConexion;

    private async Task<string> ObtenerCadenaConexionAsync()
    {
        if (_cadenaConexion is not null)
            return _cadenaConexion;

        // Evita que dos consultas simultáneas lean el archivo de configuración a la vez.
        await _candadoConfiguracion.WaitAsync();
        try
        {
            _cadenaConexion ??= (await ConfiguracionBD.CargarAsync()).ConstruirCadenaConexion();
            return _cadenaConexion;
        }
        finally
        {
            _candadoConfiguracion.Release();
        }
    }

    public async Task<MySqlConnection> AbrirConexionAsync()
    {
        var conexion = new MySqlConnection(await ObtenerCadenaConexionAsync());
        await conexion.OpenAsync();
        return conexion;
    }

    /// <summary>Devuelve la versión del servidor para mostrar el estado de la conexión.</summary>
    public async Task<string> ObtenerVersionServidorAsync()
    {
        await using var conexion = await AbrirConexionAsync();
        return conexion.ServerVersion;
    }

    /// <summary>
    /// MÉTODO GENÉRICO: ejecuta un SELECT y convierte cada fila al tipo T con la función "mapear".
    /// Se usa con Categoria, ElementoInventario, MovimientoInventario,
    /// ProductoCategoriaReporte y ResumenCategoriaReporte.
    /// </summary>
    public async Task<List<T>> ConsultarAsync<T>(string sql, Func<MySqlDataReader, T> mapear, params MySqlParameter[] parametros)
    {
        await using var conexion = await AbrirConexionAsync();
        await using var comando = CrearComando(conexion, null, sql, parametros);
        await using var lector = await comando.ExecuteReaderAsync();

        var resultado = new List<T>();
        while (await lector.ReadAsync())
            resultado.Add(mapear(lector));
        return resultado;
    }

    /// <summary>MÉTODO GENÉRICO: devuelve un único valor (COUNT, LAST_INSERT_ID...) convertido a T.</summary>
    public async Task<T> EscalarAsync<T>(string sql, params MySqlParameter[] parametros)
    {
        await using var conexion = await AbrirConexionAsync();
        await using var comando = CrearComando(conexion, null, sql, parametros);
        var valor = await comando.ExecuteScalarAsync();
        return ConvertirEscalar<T>(valor);
    }

    /// <summary>Ejecuta INSERT, UPDATE o DELETE y devuelve las filas encontradas.</summary>
    public async Task<int> EjecutarAsync(string sql, params MySqlParameter[] parametros)
    {
        await using var conexion = await AbrirConexionAsync();
        await using var comando = CrearComando(conexion, null, sql, parametros);
        return await comando.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Ejecuta varias instrucciones como una sola unidad: si alguna falla, se revierte todo.
    /// </summary>
    public async Task<T> EjecutarEnTransaccionAsync<T>(Func<MySqlConnection, MySqlTransaction, Task<T>> operaciones)
    {
        await using var conexion = await AbrirConexionAsync();
        await using var transaccion = await conexion.BeginTransactionAsync();
        try
        {
            var resultado = await operaciones(conexion, transaccion);
            await transaccion.CommitAsync();
            return resultado;
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    public static MySqlCommand CrearComando(MySqlConnection conexion, MySqlTransaction? transaccion,
        string sql, params MySqlParameter[] parametros)
    {
        var comando = new MySqlCommand(sql, conexion, transaccion);
        comando.Parameters.AddRange(parametros);
        return comando;
    }

    public static T ConvertirEscalar<T>(object? valor)
    {
        if (valor is null || valor is DBNull)
            return default!;
        return (T)Convert.ChangeType(valor, typeof(T));
    }

    /// <summary>Convierte cadenas vacías en NULL para MySQL.</summary>
    public static object ValorONulo(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? DBNull.Value : texto.Trim();
}
