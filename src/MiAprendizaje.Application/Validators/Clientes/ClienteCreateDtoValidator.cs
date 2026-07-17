using FluentValidation;
using MiAprendizaje.Application.DTOs.Clientes;

namespace MiAprendizaje.Application.Validators.Clientes;

public class ClienteCreateDtoValidator : AbstractValidator<ClienteCreateDto>
{
    public ClienteCreateDtoValidator()
    {
        RuleFor(x => x.Nombre)
            .Must(x => !string.IsNullOrWhiteSpace(x))
            .WithMessage("El nombre es obligatorio.")
            .MaximumLength(150)
            .WithMessage("El nombre no puede superar 150 caracteres.");

        RuleFor(x => x.Identidad)
            .Must(x => !string.IsNullOrWhiteSpace(x))
            .WithMessage("La identidad es obligatoria.")
            .MaximumLength(20)
            .WithMessage("La identidad no puede superar 20 caracteres.");
    }
}