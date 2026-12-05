using Products.Cqrs.Application.Abstractions;
using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Application.Productos.Commands.CrearProducto;

public sealed class CrearProductoCommandHandler(
    IProductRepository repository,
    IUnitOfWork unitOfWork) //TimeProvider timeProvider min 02:07:41
    : ICommandHandler<CrearProductoCommand, Unit>
{
    public async Task<Unit> Handle(CrearProductoCommand command, CancellationToken ct)
    {
        //await repository.EnsureUniqueNameAsync(command.Name, excludeId; null, ct);
        var producto = Product.Crear(
            command.Name, 
            command.Description, 
            command.Price, 
            command.Stock,
            command.Estado); //timeProvider.GetUtcNow().UtcDateTime para created_at
        await repository.AddAsync(producto, ct);
        await unitOfWork.SaveChangesAsync(ct); //insert retorna el id (identity de postgresql)

        return Unit.Value;  //return producto.ToResponse();
    }
}