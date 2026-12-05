using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Application.Productos.Commands.ActualizarProducto;
using Products.Cqrs.Application.Productos.Commands.CrearProducto;
using Products.Cqrs.Application.Productos.Commands.EliminarProducto;
using Products.Cqrs.Application.Productos.Commands.PatchProducto;
using Products.Cqrs.Application.Productos.Queries;
using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Api.Endpoints;

/// <summary>
/// La presentacion solo conoce ISender: GET -> Query, POST/PUT/DELETE -> Command.
/// No sabe que handler se ejecuta ni que behaviors lo envuelven.
/// </summary>
public static class ProductosEndpoints
{
    public static IEndpointRouteBuilder MapProductosEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/api/productos").WithTags("Productos");

        // ---------- Queries ----------
        group.MapGet("/", async (ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(new ListarProductosQuery(), ct)))
            .WithName("ListarProductos");

        group.MapGet("/{id:int}", async (int id, ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(new ObtenerProductoQuery(id), ct)))
            .WithName("ObtenerProducto")
            .ProducesProblem(StatusCodes.Status404NotFound);

        // ---------- Commands ----------
        group.MapPost("/", async (CrearProductoCommand command, ISender sender, CancellationToken ct) =>
        {
            //var id = await sender.Send(command, ct);
            //return TypedResults.Created($"/v1/api/productos/{id}", new { id });
            await sender.Send(command, ct);
            return TypedResults.StatusCode(StatusCodes.Status201Created);
        })
            .WithName("CrearProducto")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        group.MapPut("/{id:int}", async (int id, ActualizarProductoRequest request, ISender sender, CancellationToken ct) =>
        {
            var command = new ActualizarProductoCommand(
                id,
                request.Name,
                request.Description,
                request.Price,
                request.Stock,
                request.Estado);

            await sender.Send(command, ct);
            return TypedResults.NoContent();
        })
            .WithName("ActualizarProducto")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        group.MapPatch("/{id:int}", async (int id, PatchProductoRequest request, ISender sender, CancellationToken ct) =>
        {
            var command = new PatchProductoCommand(
                id,
                request.Name,
                request.Description,
                request.ActualizarDescription,
                request.Price,
                request.Stock,
                request.Estado,
                request.Inactivar);

            await sender.Send(command, ct);
            return TypedResults.NoContent();
        })
            .WithName("PatchProducto")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        group.MapDelete("/{id:int}", async (int id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new EliminarProductoCommand(id), ct);
            return TypedResults.NoContent();
        })
            .WithName("EliminarProducto")
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}

public sealed record ActualizarProductoRequest(
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    EstadoProducto Estado = EstadoProducto.Activo);

public sealed record PatchProductoRequest(
    string? Name = null,
    string? Description = null,
    bool ActualizarDescription = false,
    decimal? Price = null,
    int? Stock = null,
    EstadoProducto? Estado = null,
    bool? Inactivar = null);