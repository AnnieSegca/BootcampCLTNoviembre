using Microsoft.Extensions.Logging;
using Products.Cqrs.Application.Abstractions;
using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Domain.Common;
using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Application.Productos.Commands.DesactivarProducto;

public sealed class DesactivarProductoCommandHandler(
    IProductRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<DesactivarProductoCommandHandler> logger)
    : ICommandHandler<DesactivarProductoCommand, Unit>
{
    public async Task<Unit> Handle(DesactivarProductoCommand command, CancellationToken ct)
    {
        var producto = await repository.GetByIdAsync(command.Id, ct);
        if (producto is null)
            throw new DomainException($"No se encontró un producto con el id {command.Id}.");

        producto.Desactivar();
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Producto desactivado con Id {ProductId}", producto.Id);

        return Unit.Value;
    }
}