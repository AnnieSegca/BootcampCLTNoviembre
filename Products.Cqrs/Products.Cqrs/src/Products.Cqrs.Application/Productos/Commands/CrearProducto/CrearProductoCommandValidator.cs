using FluentValidation;
using Products.Cqrs.Application.Productos.Commands;
using Products.Cqrs.Domain.Productos;
namespace Products.Cqrs.Application.Productos.Commands.CrearProducto;

public sealed class CrearProductoCommandValidator : AbstractValidator<CrearProductoCommand>
{
    /*public CrearProductoCommandValidator(ProductSettings settings)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("El precio debe ser mayor o igual a 0.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("El stock debe ser mayor o igual a 0.");

        RuleFor(x => x.Estado)
                .IsInEnum().WithMessage("El estado debe ser Activo (1) o Inactivo (2).");
    }*/
  
    public CrearProductoCommandValidator(ProductSettings settings)
    {
        RuleFor(x => x.Name).ValidName();
        RuleFor(x => x.Description).ValidDescription();
        RuleFor(x => x.Price).ValidPrice();
        RuleFor(x => x.Stock).ValidStock(settings.MinimumStock);
        RuleFor(x => x.Estado).ValidEstado();
    }
}

