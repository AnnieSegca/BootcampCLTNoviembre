using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Application.Productos.Commands.PatchProducto;

public sealed record PatchProductoCommand(
    int Id,
    string? Name,
    string? Description,
    bool ActualizarDescription,
    decimal? Price,
    int? Stock,
    EstadoProducto? Estado = null,
    bool? Inactivar = null) : ICommand<Unit>;