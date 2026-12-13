using Products.Cqrs.Application.Abstractions.Messaging;

namespace Products.Cqrs.Application.Productos.Commands.DesactivarProducto;

public sealed record DesactivarProductoCommand(int Id) : ICommand<Unit>;