using System.Collections.ObjectModel;

namespace TechStock.Helpers;

public static class ColeccionExtensiones
{
    /// <summary>
    /// MÉTODO GENÉRICO: reemplaza el contenido de cualquier ObservableCollection.
    /// Se usa con ElementoInventario, Categoria, MovimientoInventario y los modelos de reportes.
    /// </summary>
    public static void ReemplazarCon<T>(this ObservableCollection<T> coleccion, IEnumerable<T> elementos)
    {
        coleccion.Clear();
        foreach (var elemento in elementos)
            coleccion.Add(elemento);
    }
}
