using System.Text.Json;
using System.Text.Json.Serialization;
using MySqlConnector;

namespace TechStock.Helpers;

/// <summary>
/// Datos de conexión a MySQL leídos del archivo externo Resources/Raw/dbconfig.json.
/// Así las credenciales no quedan escritas en el código fuente.
/// </summary>
public class ConfiguracionBD
{
    public const string NombreArchivo = "dbconfig.json";

    public string Servidor { get; set; } = "localhost";

    /// <summary>Servidor usado en Android. 10.0.2.2 es el equipo anfitrión visto desde el emulador.</summary>
    public string ServidorAndroid { get; set; } = "10.0.2.2";

    public uint Puerto { get; set; } = 3306;
    public string BaseDatos { get; set; } = "techstock";
    public string Usuario { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;

    public static async Task<ConfiguracionBD> CargarAsync()
    {
        try
        {
            await using var flujo = await FileSystem.OpenAppPackageFileAsync(NombreArchivo);
            var configuracion = await JsonSerializer.DeserializeAsync(flujo, ConfiguracionJsonContext.Default.ConfiguracionBD)
                ?? throw new InvalidOperationException("El archivo dbconfig.json está vacío.");

            if (string.IsNullOrWhiteSpace(configuracion.Usuario))
                throw new InvalidOperationException("Falta el usuario de MySQL en dbconfig.json.");

            return configuracion;
        }
        catch (FileNotFoundException)
        {
            throw new InvalidOperationException(
                "No se encontró Resources/Raw/dbconfig.json. Copie dbconfig.example.json como dbconfig.json y escriba sus datos de MySQL.");
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"El archivo dbconfig.json no tiene un formato JSON válido: {ex.Message}");
        }
    }

    public string ConstruirCadenaConexion()
    {
        var servidor = DeviceInfo.Platform == DevicePlatform.Android ? ServidorAndroid : Servidor;

        var constructor = new MySqlConnectionStringBuilder
        {
            Server = servidor,
            Port = Puerto,
            Database = BaseDatos,
            UserID = Usuario,
            Password = Contrasena,
            ConnectionTimeout = 8,
            AllowPublicKeyRetrieval = true,
            SslMode = MySqlSslMode.Preferred
        };
        return constructor.ConnectionString;
    }
}

/// <summary>Serialización JSON generada en compilación (compatible con el recorte de Android).</summary>
[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip)]
[JsonSerializable(typeof(ConfiguracionBD))]
internal partial class ConfiguracionJsonContext : JsonSerializerContext
{
}
