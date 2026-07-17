using AutoMapper;
using Moq;
using MiAprendizaje.Application.DTOs.Clientes;
using MiAprendizaje.Application.Features.Clientes.Commands.CreateCliente;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Domain.Entities;

namespace MiAprendizaje.Application.Tests.Features.Clientes.Commands.CreateCliente;

public class CreateClienteCommandHandlerTests
{
    private readonly Mock<IClienteRepository> _repositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IAuditoriaService> _auditoriaMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;

    private readonly CreateClienteCommandHandler _handler;

    public CreateClienteCommandHandlerTests()
    {
        _repositoryMock = new Mock<IClienteRepository>();
        _mapperMock = new Mock<IMapper>();
        _auditoriaMock = new Mock<IAuditoriaService>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new CreateClienteCommandHandler(
            _repositoryMock.Object,
            _mapperMock.Object,
            _unitOfWorkMock.Object,
            _auditoriaMock.Object);
    }

    [Fact]
    public async Task Handle_DebeFallar_CuandoIdentidadYaExiste()
    {
        // Arrange: preparar escenario.
        var dto = new ClienteCreateDto
        {
            Nombre = "Cristian Sanchez",
            Identidad = "0801199912345"
        };

        var command = new CreateClienteCommand(dto);

        _repositoryMock
            .Setup(x => x.ExisteIdentidadAsync(dto.Identidad))
            .ReturnsAsync(true);

        // Act: ejecutar el código que queremos probar.
        var resultado = await _handler.Handle(
            command,
            CancellationToken.None);

        // Assert: comprobar el resultado.
        Assert.False(resultado.Success);
        Assert.Equal(400, resultado.StatusCode);
        Assert.Equal(
            "Ya existe un cliente con esa identidad.",
            resultado.Message);

        // Confirmar que no intentó guardar nada.
        _repositoryMock.Verify(
            x => x.CrearAsync(It.IsAny<Cliente>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        _auditoriaMock.Verify(
            x => x.RegistrarAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<object?>(),
                It.IsAny<object?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_DebeCrearCliente_YConfirmarUnitOfWork()
    {
        // Arrange
        var dto = new ClienteCreateDto
        {
            Nombre = "Ana López",
            Identidad = "0801199812345"
        };

        var command = new CreateClienteCommand(dto);

        var entidad = new Cliente
        {
            Nombre = dto.Nombre,
            Identidad = dto.Identidad,
            FechaCreacion = DateTime.Now
        };

        _repositoryMock
            .Setup(x => x.ExisteIdentidadAsync(dto.Identidad))
            .ReturnsAsync(false);

        _mapperMock
            .Setup(x => x.Map<Cliente>(dto))
            .Returns(entidad);

        _repositoryMock
            .Setup(x => x.CrearAsync(entidad))
            .ReturnsAsync(entidad);

        /*
        * Simulamos que SQL Server generó el Id
        * cuando Unit of Work hizo el commit.
        */
        _unitOfWorkMock
            .Setup(x => x.CommitAsync(
                It.IsAny<CancellationToken>()))
            .Callback(() => entidad.Id = 25)
            .ReturnsAsync(2);

        _mapperMock
            .Setup(x => x.Map<ClienteResponseDto>(
                It.IsAny<Cliente>()))
            .Returns((Cliente cliente) =>
                new ClienteResponseDto
                {
                    Id = cliente.Id,
                    Nombre = cliente.Nombre,
                    Identidad = cliente.Identidad,
                    FechaCreacion = cliente.FechaCreacion
                });

        // Act
        var resultado = await _handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.True(resultado.Success);
        Assert.Equal(201, resultado.StatusCode);
        Assert.NotNull(resultado.Data);
        Assert.Equal(25, resultado.Data.Id);
        Assert.Equal(dto.Nombre, resultado.Data.Nombre);
        Assert.Equal(dto.Identidad, resultado.Data.Identidad);

        _repositoryMock.Verify(
            x => x.CrearAsync(entidad),
            Times.Once);

        _auditoriaMock.Verify(
            x => x.RegistrarAsync(
                "CREAR",
                "Cliente",
                It.IsAny<string?>(),
                It.IsAny<object?>(),
                It.IsAny<object?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.CommitAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

}