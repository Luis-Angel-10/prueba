using MySqlConnector;
using TechStock.Helpers;
using TechStock.Interfaces;
using TechStock.Models;

namespace TechStock.Data;

/// <summary>
/// CLASE GENÉRICA CON RESTRICCIÓN "where T : EntidadBase" (y además clase abstracta).
/// Contiene el CRUD común; cada repositorio concreto solo define su SQL y su mapeo.
/// Se usa con: Categoria, ElementoInventario y MovimientoInventario.
/// La restricción permite usar entidad.Id, entidad.EsNueva y la validación de IValidable.
/// </summary>
public abstract class RepositorioBase<T> : IRepositorio<T> where T : EntidadBase
{
    protected RepositorioBase(BaseDatos baseDatos)
    {
        Bd = baseDatos;
    }

    protected BaseDatos Bd { get; }

    /// <summary>Nombre de la tabla principal en MySQL.</summary>
    protected abstract string Tabla { get; }

    /// <summary>SELECT ... FROM ... [JOIN ...] sin WHERE ni ORDER BY.</summary>
    protected abstract string ConsultaBase { get; }

    /// <summary>Columna id con su alias, por ejemplo "p.id".</summary>
    protected abstract string ColumnaId { get; }

    protected abstract string OrdenPredeterminado { get; }

    /// <summary>Convierte una fila del lector en un objeto T.</summary>
    protected abstract T Mapear(MySqlDataReader lector);

    protected abstract Task<int> InsertarAsync(T entidad);

    protected abstract Task ActualizarAsync(T entidad);

    // ---------- READ ----------
    public virtual Task<List<T>> ObtenerTodosAsync() =>
        Bd.ConsultarAsync($"{ConsultaBase} ORDER BY {OrdenPredeterminado}", Mapear);

    public async Task<T?> ObtenerPorIdAsync(int id)
    {
        var lista = await Bd.ConsultarAsync($"{ConsultaBase} WHERE {ColumnaId} = @id", Mapear,
            new MySqlParameter("@id", id));
        return lista.FirstOrDefault();
    }

    public Task<int> ContarAsync() => Bd.EscalarAsync<int>($"SELECT COUNT(*) FROM {Tabla}");

    // ---------- CREATE / UPDATE ----------
    public async Task<int> GuardarAsync(T entidad)
    {
        // Método genérico ValidadorHelper.AsegurarValido<T> (T es IValidable porque hereda de EntidadBase).
        ValidadorHelper.AsegurarValido(entidad);

        if (entidad.EsNueva)
            entidad.Id = await InsertarAsync(entidad);
        else
            await ActualizarAsync(entidad);

        return entidad.Id;
    }

    // ---------- DELETE ----------
    public virtual async Task<bool> EliminarAsync(int id)
    {
        var filas = await Bd.EjecutarAsync($"DELETE FROM {Tabla} WHERE id = @id", new MySqlParameter("@id", id));
        return filas > 0;
    }
}
