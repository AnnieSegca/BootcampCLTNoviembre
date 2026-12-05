using FluentValidation;

namespace Products.Cqrs.Application.Productos.Commands.PatchProducto;

public sealed class PatchProductoCommandValidator : AbstractValidator<PatchProductoCommand>
{
    public PatchProductoCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id del producto debe ser mayor a 0.");

        When(x => x.Name is not null, () =>
        {
            RuleFor(x => x.Name!)
                .NotEmpty().WithMessage("El nombre del producto no puede estar vacío.");
        });

        When(x => x.Price is not null, () =>
        {
            RuleFor(x => x.Price!.Value)
                .GreaterThanOrEqualTo(0).WithMessage("El precio no puede ser negativo.");
        });

        When(x => x.Stock is not null, () =>
        {
            RuleFor(x => x.Stock!.Value)
                .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo.");
        });

        When(x => x.Estado is not null, () =>
        {
            RuleFor(x => x.Estado!.Value)
                .IsInEnum().WithMessage("El estado debe ser Activo (1) o Inactivo (2).");
        });
    }
}