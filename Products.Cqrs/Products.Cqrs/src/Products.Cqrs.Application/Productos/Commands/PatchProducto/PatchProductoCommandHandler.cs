using Microsoft.Extensions.Logging;
using Products.Cqrs.Application.Abstractions;
using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Application.Common;
using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Application.Productos.Commands.PatchProducto;

public sealed class PatchProductoCommandHandler(
    IProductRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<PatchProductoCommandHandler> logger)
    : ICommandHandler<PatchProductoCommand, Unit>
{
    public async Task<Unit> Handle(PatchProductoCommand command, CancellationToken ct)
    {
        var producto = await repository.GetByIdAsync(command.Id, ct)
            ?? throw new NotFoundException($"Producto con Id {command.Id} no encontrado.");

        producto.ActualizarParcial(
            command.Name,
            command.Description,
            command.ActualizarDescription,
            command.Price,
            command.Stock,
            command.Estado,
            command.Inactivar);

        repository.Update(producto);
        await unitOfWork.SaveChangesAsync(ct);
        logger.LogInformation("Producto modificado parcialmente {ProductId} {ProductName}", producto.Id, producto.Name);

        return Unit.Value;
    }
}