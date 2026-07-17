using Microsoft.EntityFrameworkCore;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Domain.Entities;
using MiAprendizaje.Infrastructure.Persistence.Context;

namespace MiAprendizaje.Infrastructure.Persistence.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly ApplicationDbContext _context;

    public ClienteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> ObtenerTodosAsync()
    {
        return await _context.Clientes.ToListAsync();
    }

    public async Task<bool> ExisteIdentidadAsync(string identidad)
    {
        return await _context.Clientes
            .AnyAsync(x => x.Identidad == identidad);
    }
    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        return await _context.Clientes.FindAsync(id);
    }

    public Task<Cliente> CrearAsync(Cliente cliente)
    {
        _context.Clientes.Add(cliente);

        return Task.FromResult(cliente);
    }

    public Task ActualizarAsync(Cliente cliente)
    {
        _context.Clientes.Update(cliente);

        return Task.CompletedTask;
    }

   public Task EliminarAsync(Cliente cliente)
    {
        _context.Clientes.Remove(cliente);

        return Task.CompletedTask;
    }
}