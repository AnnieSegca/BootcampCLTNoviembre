using FluentValidation;

namespace Products.Cqrs.Application.Productos.Commands.ActivarProducto;

internal sealed class ActivarProductoCommandValidator : AbstractValidator<ActivarProductoCommand>
{
    public ActivarProductoCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("El identificador del producto debe ser mayor a 0.");
    }
}