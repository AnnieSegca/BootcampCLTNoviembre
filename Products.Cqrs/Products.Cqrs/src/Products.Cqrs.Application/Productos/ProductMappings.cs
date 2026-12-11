using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Application.Productos;

public static class ProductMappings
{
    public static ProductoResumenResponse ToResumenResponse(this Product producto) =>
        new(
            producto.Id,
            producto.Name,
            producto.Price,
            producto.Stock,
            producto.Estado,
            producto.CreatedAt,
            producto.UpdatedAt);

    public static ProductoDetalleResponse ToDetalleResponse(this Product producto) =>
        new(
            producto.Id,
            producto.Name,
            producto.Description,
            producto.Price,
            producto.Stock,
            producto.Estado,
            producto.CreatedAt,
            producto.UpdatedAt);
}