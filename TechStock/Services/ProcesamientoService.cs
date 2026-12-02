using System.Diagnostics;
using TechStock.Models;

namespace TechStock.Services;

/// <summary>
/// Revisión concurrente del inventario (operación larga para la demostración de hilos).
///
/// - Task.Run: saca todo el trabajo del hilo de la interfaz.
/// - Parallel.ForEachAsync: revisa varios productos al mismo tiempo (3 hilos).
/// - IProgress&lt;T&gt;: informa el avance a la barra de progreso.
/// - CancellationToken: detiene la revisión cuando el usuario pulsa "Cancelar".
/// - Interlocked: contadores compartidos sin condiciones de carrera.
/// - lock: protege la suma del valor total (decimal no admite Interlocked).
/// </summary>
public class ProcesamientoService
{
    public const int HilosSimultaneos = 3;

    // Recurso compartido protegido con lock
    private readonly object _candado = new();
    private decimal _valorTotal;

    // Recursos compartidos protegidos con Interlocked
    private int _procesados;
    private int _conAlerta;

    public Task<ResumenProcesamiento> RevisarInventarioAsync(
        IReadOnlyList<(ElementoInventario Producto, int Ronda)> trabajos,
        IProgress<ProgresoProcesamiento> progreso,
        Action<ResultadoRevision> alTerminarProducto,
        CancellationToken token)
    {
        return Task.Run(async () =>
        {
            ReiniciarContadores();
            var cronometro = Stopwatch.StartNew();
            var cancelado = false;

            var opciones = new ParallelOptions
            {
                MaxDegreeOfParallelism = HilosSimultaneos,
                CancellationToken = token
            };

            try
            {
                await Parallel.ForEachAsync(trabajos, opciones, async (trabajo, ct) =>
                {
                    var producto = trabajo.Producto;

                    // Revisión simulada: cada clase derivada define su propio tiempo (polimorfismo).
                    await Task.Delay(producto.TiempoRevisionMs, ct);

                    // Llamadas polimórficas sobre el tipo base ElementoInventario.
                    var valor = producto.CalcularValorInventario();
                    var estado = producto.EvaluarStock();
                    var requiereAtencion = producto.RequiereReabastecimiento;

                    lock (_candado)
                    {
                        _valorTotal += valor;
                    }

                    if (requiereAtencion)
                        Interlocked.Increment(ref _conAlerta);

                    var numero = Interlocked.Increment(ref _procesados);

                    alTerminarProducto(new ResultadoRevision(
                        numero,
                        trabajo.Ronda,
                        producto.TipoDescripcion,
                        producto.Describir(),
                        estado,
                        valor,
                        requiereAtencion,
                        Environment.CurrentManagedThreadId));

                    progreso.Report(new ProgresoProcesamiento(
                        numero,
                        trabajos.Count,
                        Volatile.Read(ref _conAlerta),
                        ObtenerValorTotal(),
                        cronometro.Elapsed));
                });
            }
            catch (OperationCanceledException)
            {
                cancelado = true;
            }

            cronometro.Stop();
            return new ResumenProcesamiento(
                Volatile.Read(ref _procesados),
                trabajos.Count,
                Volatile.Read(ref _conAlerta),
                ObtenerValorTotal(),
                cancelado,
                cronometro.Elapsed);
        }, CancellationToken.None);
    }

    private decimal ObtenerValorTotal()
    {
        lock (_candado)
        {
            return _valorTotal;
        }
    }

    private void ReiniciarContadores()
    {
        lock (_candado)
        {
            _valorTotal = 0;
        }
        Interlocked.Exchange(ref _procesados, 0);
        Interlocked.Exchange(ref _conAlerta, 0);
    }
}
