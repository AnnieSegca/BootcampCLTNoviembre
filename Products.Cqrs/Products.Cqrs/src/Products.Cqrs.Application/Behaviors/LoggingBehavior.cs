using Microsoft.Extensions.Logging;
using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Application.Common;
using Products.Cqrs.Domain.Common;
using System.Diagnostics;
using FluentValidation;

namespace Products.Cqrs.Application.Behaviors;


/// <summary>Registra cada request y su duracion. Ejemplo de preocupacion transversal en el pipeline.</summary>
internal sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var nombre = typeof(TRequest).Name;
        var inicio = Stopwatch.GetTimestamp();
        logger.LogDebug("Ejecutando {Request}", nombre);
        try
        {
            var response = await next();
            //logger.LogInformation("{Request} completado en {Ms:N1} ms", nombre, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            logger.LogDebug("{Request} completado en {ElapsedMs:N1} ms", nombre, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            return response;
        }
        catch (Exception ex) when (ex is ValidationException or DomainException or NotFoundException)
        {
            //logger.LogWarning("{Request} fallo en {Ms:N1} ms: {Error}", nombre, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds, ex.Message);
            // Rechazo esperado (4xx): no es un fallo del sistema.
            logger.LogDebug("{Request} rechazado en {ElapsedMs:N1} ms: {Reason}", nombre, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds, ex.Message);
            throw;
        }
        catch (Exception)
        {
            logger.LogDebug("{Request} fallo en {ElapsedMs:N1} ms (el detalle se registra en el manejador global)", nombre, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            throw;
        }
    }
}

