using Microsoft.EntityFrameworkCore;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Domain.Entities;
using MiAprendizaje.Infrastructure.Persistence.Context;

namespace MiAprendizaje.Infrastructure.Persistence.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly ApplicationDbContext _context;

    public ProductoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Producto>> ObtenerTodosAsync()
    {
        return await _context.Productos.ToListAsync();
    }

    public async Task<Producto?> ObtenerPorIdAsync(int id)
    {
        return await _context.Productos.FindAsync(id);
    }

    public Task<Producto> CrearAsync(Producto producto)
    {
        _context.Productos.Add(producto);

        return Task.FromResult(producto);
    }

    public Task ActualizarAsync(Producto producto)
    {
        _context.Productos.Update(producto);

        return Task.CompletedTask;
    }

   public Task EliminarAsync(Producto producto)
    {
        _context.Productos.Remove(producto);

        return Task.CompletedTask;
    }
}