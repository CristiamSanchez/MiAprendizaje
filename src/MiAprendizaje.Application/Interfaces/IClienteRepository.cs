using MiAprendizaje.Domain.Entities;

namespace MiAprendizaje.Application.Interfaces;

public interface IClienteRepository
{
    Task<List<Cliente>> ObtenerTodosAsync();
    Task<Cliente?> ObtenerPorIdAsync(int id);
    Task<Cliente> CrearAsync(Cliente cliente);
    Task ActualizarAsync(Cliente cliente);
    Task EliminarAsync(Cliente cliente);
    Task<bool> ExisteIdentidadAsync(string identidad);

}