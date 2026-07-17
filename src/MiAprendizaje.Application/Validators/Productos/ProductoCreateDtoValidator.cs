using FluentValidation;
using MiAprendizaje.Application.DTOs.Productos;

namespace MiAprendizaje.Application.Validators.Productos;

public class ProductoCreateDtoValidator : AbstractValidator<ProductoCreateDto>
{
    public ProductoCreateDtoValidator()
    {
        RuleFor(x => x.Nombre)
            .Must(x => !string.IsNullOrWhiteSpace(x))
            .WithMessage("El nombre es obligatorio.")
            .MaximumLength(150)
            .WithMessage("El nombre no puede superar 150 caracteres.");

        RuleFor(x => x.Descripcion)
            .MaximumLength(500)
            .WithMessage("La descripción no puede superar 500 caracteres.");
    }
}

