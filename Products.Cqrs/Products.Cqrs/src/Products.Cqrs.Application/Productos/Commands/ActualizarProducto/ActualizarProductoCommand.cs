

using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Application.Productos.Commands.ActualizarProducto;

public sealed record ActualizarProductoCommand(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    EstadoProducto Estado = EstadoProducto.Activo) : ICommand<Unit>;
