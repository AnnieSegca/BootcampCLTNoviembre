using Microsoft.Extensions.Logging;
using Products.Cqrs.Application.Abstractions;
using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Application.Common;
using Products.Cqrs.Application.Productos.Commands.PatchProducto;
using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Application.Productos.Commands.ActualizarProducto;

public sealed class ActualizarProductoCommandHandler(
    IProductRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<ActualizarProductoCommandHandler> logger)
    : ICommandHandler<ActualizarProductoCommand, Unit>
{
    public async Task<Unit> Handle(ActualizarProductoCommand command, CancellationToken ct)
    {
        var producto = await repository.GetByIdAsync(command.Id, ct)
            ?? throw new NotFoundException($"Producto con Id {command.Id} no encontrado.");
        if (command.Name is not null)
            await repository.EnsureUniqueNameAsync(command.Name, excludeId: producto.Id, ct);

        producto.Actualizar(
            command.Name ?? producto.Name, 
            command.Description, 
            command.Price, 
            command.Stock,
            command.Estado);
        repository.Update(producto);
        await unitOfWork.SaveChangesAsync(ct);
        logger.LogInformation("Producto modificado parcialmente {ProductId} {ProductName}", producto.Id, producto.Name);

        return Unit.Value;
    }
}