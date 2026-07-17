using FluentValidation;
using MiAprendizaje.Application.DTOs.Clientes;

namespace MiAprendizaje.Application.Validators.Clientes;

public class ClienteUpdateDtoValidator : AbstractValidator<ClienteUpdateDto>
{
    public ClienteUpdateDtoValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres.");

        RuleFor(x => x.Identidad)
            .NotEmpty().WithMessage("La identidad es obligatoria.")
            .MaximumLength(20).WithMessage("La identidad no puede superar 20 caracteres.");
    }
}