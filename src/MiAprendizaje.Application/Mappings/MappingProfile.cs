using AutoMapper;
using MiAprendizaje.Application.DTOs.Clientes;
using MiAprendizaje.Application.DTOs.Productos;
using MiAprendizaje.Domain.Entities;

namespace MiAprendizaje.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Cliente, ClienteResponseDto>();
        CreateMap<ClienteCreateDto, Cliente>();
        CreateMap<ClienteUpdateDto, Cliente>();

        CreateMap<Producto, ProductoResponseDto>();
        CreateMap<ProductoCreateDto, Producto>();
        CreateMap<ProductoUpdateDto, Producto>();
    }
}