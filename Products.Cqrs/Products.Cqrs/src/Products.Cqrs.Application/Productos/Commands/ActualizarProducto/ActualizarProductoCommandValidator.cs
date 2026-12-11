using FluentValidation;
using Products.Cqrs.Application.Productos.Commands;

namespace Products.Cqrs.Application.Productos.Commands.ActualizarProducto;

public sealed class ActualizarProductoCommandValidator : AbstractValidator<ActualizarProductoCommand>
{
    public ActualizarProductoCommandValidator(ProductSettings settings)
    {
        /*RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id del producto debe ser mayor a 0.");

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El Id del producto es obligatorio.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("El precio debe ser mayor o igual a 0.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("El stock debe ser mayor o igual a 0.");

        RuleFor(x => x.Estado)
                .IsInEnum().WithMessage("El estado debe ser Activo (1) o Inactivo (2).");*/
        RuleFor(x => x.Id).ValidId();
        RuleFor(x => x.Name).ValidName();
        RuleFor(x => x.Description).ValidDescription();
        RuleFor(x => x.Price).ValidPrice();
        RuleFor(x => x.Stock).ValidStock(settings.MinimumStock);
        RuleFor(x => x.Estado).ValidEstado();
    }


}