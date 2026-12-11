using Microsoft.Extensions.Logging;
using Products.Cqrs.Application.Abstractions;
using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Application.Productos;
using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Application.Productos.Commands.CrearProducto;

public sealed class CrearProductoCommandHandler(
    IProductRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<CrearProductoCommandHandler> logger) 
    : ICommandHandler<CrearProductoCommand, ProductoDetalleResponse>
{
    public async Task<ProductoDetalleResponse> Handle(CrearProductoCommand command, CancellationToken ct)
    {
        await repository.EnsureUniqueNameAsync(command.Name, excludeId: null, ct);
        var producto = Product.Crear(
            command.Name, 
            command.Description, 
            command.Price, 
            command.Stock,
            command.Estado); //timeProvider.GetUtcNow().UtcDateTime para created_at
        await repository.AddAsync(producto, ct);
        await unitOfWork.SaveChangesAsync(ct); //insert retorna el id (identity de postgresql)
        logger.LogInformation("Producto creado {ProductId} {ProductName} (stock {Stock}, precio {Price})",
            producto.Id, producto.Name, producto.Stock, producto.Price);

        return producto.ToDetalleResponse();  //return producto.ToResponse();
    }
}