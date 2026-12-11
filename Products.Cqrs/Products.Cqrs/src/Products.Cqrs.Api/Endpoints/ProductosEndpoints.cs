using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Application.Productos;
using Products.Cqrs.Application.Productos.Commands.ActivarProducto;
using Products.Cqrs.Application.Productos.Commands.ActualizarProducto;
using Products.Cqrs.Application.Productos.Commands.CrearProducto;
using Products.Cqrs.Application.Productos.Commands.DesactivarProducto;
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
            //await sender.Send(command, ct);
            //return TypedResults.StatusCode(StatusCodes.Status201Created);
            var response = await sender.Send(command, ct);
            return TypedResults.Created($"/api/products/{response.Id}", response);
        })
            .WithName("CrearProducto")
            .Produces<ProductoDetalleResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
        //actualizar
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
        //actualizar parcial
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

        // borrado logico
        group.MapPatch("/{id:int}/desactivar", async (int id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new DesactivarProductoCommand(id), ct);
            return TypedResults.NoContent();
        })
            .WithName("DesactivarProducto")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        //activar
        group.MapPatch("/{id:int}/activar", async (int id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new ActivarProductoCommand(id), ct);
            return TypedResults.NoContent();
        })
            .WithName("ActivarProducto")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        //borrar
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