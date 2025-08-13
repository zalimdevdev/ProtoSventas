using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProtoSventas.Models;

public class DetalleFactura
{
    [Key]
    public int IdDetalle { get; set; }

    [Required]
    public int Cantidad { get; set; }

    [Required]
    [Column(TypeName = "decimal(10, 2)")]
    [Display(Name = "Precio Unitario")]
    public decimal PrecioUnitario { get; set; } // Se guarda el precio al momento de la venta

    [Required]
    [Column(TypeName = "decimal(10, 2)")]
    public decimal SubtotalLinea { get; set; }

    // --- Relaciones ---

    // Foreign Key para Factura
    public int IdFactura { get; set; }
    [ForeignKey("IdFactura")]
    public virtual Factura? Factura { get; set; }

    // Foreign Key para Producto
    public int IdProducto { get; set; }
    [ForeignKey("IdProducto")]
    public virtual Producto? Producto { get; set; }
}