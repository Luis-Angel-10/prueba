using TechStock.Interfaces;

namespace TechStock.Models;

/// <summary>
/// CLASE ABSTRACTA 1: raíz de todas las entidades que se guardan en MySQL.
/// Encapsula el identificador y la fecha de creación con validaciones
/// y obliga a cada entidad a describirse y validarse a sí misma.
/// </summary>
public abstract class EntidadBase : IValidable
{
    private int _id;
    private DateTime _fechaCreacion = DateTime.Now;

    public int Id
    {
        get => _id;
        set
        {
            if (value < 0)
                throw new ArgumentException("El identificador no puede ser negativo.");
            _id = value;
        }
    }

    public DateTime FechaCreacion
    {
        get => _fechaCreacion;
        set
        {
            if (value == default)
                throw new ArgumentException("La fecha de creación no es válida.");
            _fechaCreacion = value;
        }
    }

    /// <summary>Verdadero cuando la entidad aún no existe en la base de datos.</summary>
    public bool EsNueva => _id == 0;

    /// <summary>Texto breve que describe la entidad. Cada clase derivada decide cómo.</summary>
    public abstract string Describir();

    /// <summary>Reglas de negocio de la entidad (implementación de IValidable).</summary>
    public abstract IReadOnlyList<string> Validar();

    public bool EsValido => Validar().Count == 0;

    public override string ToString() => Describir();
}
