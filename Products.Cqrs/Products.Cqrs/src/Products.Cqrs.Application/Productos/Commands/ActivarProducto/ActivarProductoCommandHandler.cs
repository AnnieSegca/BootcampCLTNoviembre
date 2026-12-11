using Microsoft.Extensions.Logging;
using Products.Cqrs.Application.Abstractions;
using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Domain.Common;
using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Application.Productos.Commands.ActivarProducto;

public sealed class ActivarProductoCommandHandler(
    IProductRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<ActivarProductoCommandHandler> logger)
    : ICommandHandler<ActivarProductoCommand, Unit>
{
    public async Task<Unit> Handle(ActivarProductoCommand command, CancellationToken ct)
    {
        var producto = await repository.GetByIdAsync(command.Id, ct);
        if (producto is null)
            throw new DomainException($"No se encontró un producto con el id {command.Id}.");

        producto.Activar();
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Producto activado con Id {ProductId}", producto.Id);

        return Unit.Value;
    }
}