using MySqlConnector;

namespace TechStock.Helpers;

/// <summary>Convierte excepciones técnicas en mensajes comprensibles para el usuario.</summary>
public static class MensajesError
{
    public static string Traducir(Exception ex) => ex switch
    {
        MySqlException mysql => TraducirMySql(mysql),
        ArgumentException or InvalidOperationException => ex.Message,
        TimeoutException => "La base de datos tardó demasiado en responder. Intente de nuevo.",
        OperationCanceledException => "La operación fue cancelada.",
        _ => $"Ocurrió un error inesperado: {ex.Message}"
    };

    private static string TraducirMySql(MySqlException ex) => ex.Number switch
    {
        1042 or 2002 or 2003 =>
            "No se pudo conectar con el servidor MySQL. Verifique que el servicio esté iniciado y los datos de dbconfig.json.",
        1045 => "MySQL rechazó el usuario o la contraseña configurados en dbconfig.json.",
        1049 => "No existe la base de datos 'techstock'. Ejecute el script database/01_techstock.sql.",
        1062 => "Ya existe un registro con ese nombre.",
        1451 => "No se puede eliminar porque existen registros relacionados.",
        1452 => "El registro relacionado (categoría o producto) ya no existe.",
        3819 => "MySQL rechazó el dato porque no cumple una restricción CHECK.",
        _ when ex.ErrorCode == MySqlErrorCode.UnableToConnectToHost =>
            "No se pudo conectar con el servidor MySQL. Verifique que el servicio esté iniciado.",
        _ => $"Error de MySQL ({ex.Number}): {ex.Message}"
    };
}
