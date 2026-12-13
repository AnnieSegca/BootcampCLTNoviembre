using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Infraestructure.Persistence;

/// <summary>Datos de ejemplo. Se crean usando el propio dominio, respetando sus reglas.</summary>
public static class DatosIniciales
{
    internal static void Cargar(ProductosDbContext db)
    {
        if (db.Productos.Any())
            return;

        var teclado = Product.Crear("Teclado Mecanico", "Switch tactil", 250_000m, 15);
        var mouse = Product.Crear("Mouse Inalambrico", "Ergonomico", 120_000m, 30);

        db.Productos.AddRange(teclado, mouse);
        db.SaveChanges();
    }
}