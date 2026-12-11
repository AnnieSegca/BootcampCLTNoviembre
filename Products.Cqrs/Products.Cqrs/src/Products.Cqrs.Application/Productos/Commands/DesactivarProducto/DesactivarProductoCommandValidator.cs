using FluentValidation;

namespace Products.Cqrs.Application.Productos.Commands.DesactivarProducto;

internal sealed class DesactivarProductoCommandValidator : AbstractValidator<DesactivarProductoCommand>
{
    public DesactivarProductoCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("El identificador del producto debe ser mayor a 0.");
    }
}