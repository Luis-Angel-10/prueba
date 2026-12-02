using TechStock.Models;

namespace TechStock.Interfaces;

/// <summary>
/// Operaciones CRUD comunes a cualquier entidad persistida en MySQL.
/// La restricción "where T : EntidadBase" garantiza que T tenga Id y sea validable.
/// </summary>
public interface IRepositorio<T> where T : EntidadBase
{
    Task<List<T>> ObtenerTodosAsync();
    Task<T?> ObtenerPorIdAsync(int id);
    Task<int> GuardarAsync(T entidad);
    Task<bool> EliminarAsync(int id);
    Task<int> ContarAsync();
}
