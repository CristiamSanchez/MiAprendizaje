using FluentValidation;
using MiAprendizaje.Application.Validators.Clientes;

namespace MiAprendizaje.Application.Features.Clientes.Commands.CreateCliente;

public class CreateClienteCommandValidator
    : AbstractValidator<CreateClienteCommand>
{
    public CreateClienteCommandValidator()
    {
        RuleFor(x => x.Request)
            .NotNull()
            .WithMessage("Los datos del cliente son obligatorios.")
            .SetValidator(new ClienteCreateDtoValidator());
    }
}
