namespace TechStock.Models;

/// <summary>Avance que se envía a la interfaz mediante IProgress&lt;T&gt;.</summary>
public record ProgresoProcesamiento(
    int Procesados,
    int Total,
    int ConAlerta,
    decimal ValorAcumulado,
    TimeSpan Transcurrido)
{
    public double Fraccion => Total == 0 ? 0 : (double)Procesados / Total;
}

/// <summary>Resultado de revisar un producto (se agrega a la lista desde MainThread).</summary>
public record ResultadoRevision(
    int Numero,
    int Ronda,
    string Tipo,
    string Descripcion,
    string EstadoStock,
    decimal Valor,
    bool RequiereAtencion,
    int HiloId);

/// <summary>Totales finales de la operación.</summary>
public record ResumenProcesamiento(
    int Procesados,
    int Total,
    int ConAlerta,
    decimal ValorTotal,
    bool Cancelado,
    TimeSpan Duracion);
