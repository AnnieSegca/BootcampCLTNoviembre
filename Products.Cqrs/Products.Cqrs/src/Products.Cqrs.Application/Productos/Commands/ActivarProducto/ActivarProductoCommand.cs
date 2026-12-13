using Products.Cqrs.Application.Abstractions.Messaging;

namespace Products.Cqrs.Application.Productos.Commands.ActivarProducto;

public sealed record ActivarProductoCommand(int Id) : ICommand<Unit>;