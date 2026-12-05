using Products.Cqrs.Domain.Common;

namespace Products.Cqrs.Domain.Productos;

    public class Product : Entity
{
    public const int NameMaxLength = 150;
    public const int DescriptionMaxLength = 500;
    private Product() { }

    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public EstadoProducto Estado { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }


    public static Product Crear(string name, string? description, decimal price, int stock, EstadoProducto estado = EstadoProducto.Activo)
    {
        Validar(name, description, price, stock);
        ValidarEstado(estado);

        return new Product
        {            
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Price = price,
            Stock = stock,
            Estado = estado,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };
    }

    public void Actualizar(string name, string? description, decimal price, int stock, EstadoProducto estado)
    {
        Validar(name, description, price, stock);
        ValidarEstado(estado);

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        Price = price;
        Stock = stock;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ActualizarParcial(
    string? name = null,
    string? description = null,
    bool actualizarDescription = false,
    decimal? price = null,
    int? stock = null,
    EstadoProducto? estado = null,
    bool? inactivar = null)
    {
        var nuevoNombre = name is not null ? name.Trim() : Name;
        var nuevaDescripcion = actualizarDescription
            ? (string.IsNullOrWhiteSpace(description) ? null : description.Trim())
            : Description;
        var nuevoPrecio = price ?? Price;
        var nuevoStock = stock ?? Stock;

        Validar(nuevoNombre, nuevaDescripcion, nuevoPrecio, nuevoStock);

        Name = nuevoNombre;
        Description = nuevaDescripcion;
        Price = nuevoPrecio;
        Stock = nuevoStock;

        if (inactivar == true)
        {
            Desactivar();
            return;
        }

        if (estado.HasValue)
        {
            ValidarEstado(estado.Value);
            Estado = estado.Value;
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void AjustarStock(int cantidad)
    {
        var nuevoStock = Stock + cantidad;
        if (nuevoStock < 0)
            throw new DomainException("El stock resultante no puede ser negativo.");

        Stock = nuevoStock;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Desactivar() {
        Estado = EstadoProducto.Inactivo;
        UpdatedAt = DateTime.UtcNow;
    } 

    public void Activar() {
        Estado = EstadoProducto.Activo;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void ValidarEstado(EstadoProducto estado)
    {
        if (!Enum.IsDefined(typeof(EstadoProducto), estado))
            throw new DomainException("El estado del producto no es válido.");
    }
    private static void Validar(string name, string? description, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del producto es obligatorio.");
        if (name.Trim().Length > NameMaxLength)
            throw new DomainException($"El nombre no puede superar los {NameMaxLength} caracteres.");
        if (description is not null && description.Trim().Length > DescriptionMaxLength)
            throw new DomainException($"La descripcion no puede superar los {DescriptionMaxLength} caracteres."); 
        if (price < 0)
            throw new DomainException("El precio no puede ser negativo.");
        if (stock < 0)
            throw new DomainException("El stock no puede ser negativo.");
    }
}


