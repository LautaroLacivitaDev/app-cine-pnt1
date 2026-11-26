using System.ComponentModel.DataAnnotations;

namespace AppCine.Models;

public class Compra : IEntidad
{
    /// <summary>Máximo de entradas que se pueden comprar de una vez.</summary>
    public const int MaximoEntradas = 10;

    public int Id { get; set; }

    [Display(Name = "Fecha de compra")]
    public DateTime FechaHora { get; set; }

    /// <summary>Se guarda al comprar para que no cambie si después cambian los precios.</summary>
    public decimal Total { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public ICollection<Entrada> Entradas { get; set; } = new List<Entrada>();
    public ICollection<ItemCandy> ItemsCandy { get; set; } = new List<ItemCandy>();
}

/// <summary>Producto de la confitería disponible para agregar a una compra.</summary>
public class ProductoCandy : IEntidad, IActivable
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80, ErrorMessage = "El nombre admite hasta 80 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Range(0.01, 10_000_000, ErrorMessage = "El precio tiene que ser mayor a 0.")]
    public decimal Precio { get; set; }

    public bool Activo { get; set; } = true;

    public ICollection<ItemCandy> Items { get; set; } = new List<ItemCandy>();
}

/// <summary>Producto de confitería elegido dentro de una compra. Precio guardado para que no cambie retroactivamente.</summary>
public class ItemCandy : IEntidad
{
    public int Id { get; set; }

    public int CompraId { get; set; }
    public Compra? Compra { get; set; }

    public int ProductoCandyId { get; set; }
    public ProductoCandy? ProductoCandy { get; set; }

    [Range(1, 20, ErrorMessage = "La cantidad tiene que estar entre 1 y 20.")]
    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal => Cantidad * PrecioUnitario;
}

/// <summary>Una butaca de una función. El índice único función + fila + butaca impide venderla dos veces.</summary>
public class Entrada : IEntidad
{
    public int Id { get; set; }

    public int CompraId { get; set; }
    public Compra? Compra { get; set; }

    public int FuncionId { get; set; }
    public Funcion? Funcion { get; set; }

    /// <summary>Número de fila, desde 1.</summary>
    public int Fila { get; set; }

    /// <summary>Número de butaca dentro de la fila, desde 1.</summary>
    public int Butaca { get; set; }

    /// <summary>Precio de la función al momento de comprar.</summary>
    public decimal Precio { get; set; }

    public string Ubicacion => $"Fila {Fila}, butaca {Butaca}";
}
