namespace TechStock.Interfaces;

/// <summary>
/// Contrato para los elementos que tienen existencias físicas en el almacén.
/// </summary>
public interface IInventariable
{
    int Existencias { get; }

    /// <summary>Cantidad mínima que debe haber en almacén antes de reabastecer.</summary>
    int StockMinimo { get; }

    bool RequiereReabastecimiento { get; }

    /// <summary>Aumenta las existencias. La cantidad debe ser mayor que cero.</summary>
    void RegistrarEntrada(int cantidad);

    /// <summary>Disminuye las existencias. No permite dejar existencias negativas.</summary>
    void RegistrarSalida(int cantidad);

    /// <summary>Valor monetario de las existencias del elemento.</summary>
    decimal CalcularValorInventario();
}
