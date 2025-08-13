using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProtoSventas.Models;

public class Producto
{

 [Key]
    public int IdProducto { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Código de Barras")]
    public string? CodigoBarras { get; set; }

    [Required]
    [StringLength(255)]
    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    [Required]
    [Column(TypeName = "decimal(10, 2)")]
    [Display(Name = "Precio de Compra")]
    public decimal PrecioCompra { get; set; }

    [Required]
    [Column(TypeName = "decimal(10, 2)")]
    [Display(Name = "Precio de Venta")]
    public decimal PrecioVenta { get; set; }

    [Required]
    [Display(Name = "Stock Actual")]
    public int StockActual { get; set; }

    [Display(Name = "Stock Mínimo")]
    public int StockMinimo { get; set; }

    [Required]
    public bool AplicaImpuesto { get; set; }

    public bool Activo { get; set; } = true;

    // --- Relaciones ---

    // Foreign Key para Categoria
    public int IdCategoria { get; set; }
    [ForeignKey("IdCategoria")]
    public virtual Categoria? Categoria { get; set; }

    // Foreign Key para Proveedor
    public int IdProveedor { get; set; }
    [ForeignKey("IdProveedor")]
    public virtual Proveedor? Proveedor { get; set; }

    // Un producto puede estar en muchos detalles de factura
    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

}