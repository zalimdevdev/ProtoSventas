using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProtoSventas.Models;

public class Factura
{
    [Key]
    public int IdFactura { get; set; }

    [Required]
   [StringLength(50)]
    [Display(Name = "Número de Factura")]
    public string? NumeroFactura { get; set; }

    [Required]
    public DateTime FechaHora { get; set; }

    [Required]
   [Column(TypeName = "decimal(10, 2)")]
    public decimal Subtotal { get; set; }

    [Required]
   [Column(TypeName = "decimal(10, 2)")]
    public decimal Impuesto { get; set; }
    
   [Column(TypeName = "decimal(10, 2)")]
    public decimal Descuento { get; set; }

    [Required]
    [Column(TypeName = "decimal(10, 2)")]
    public decimal Total { get; set; }

    [Required]
    [StringLength(20)]
    public string? Estado { get; set; } // "Pagada", "Pendiente", "Anulada"

    // --- Relaciones ---

    // Foreign Key para Cliente (puede ser nulo para cliente genérico)
    public int? IdCliente { get; set; }
    [ForeignKey("IdCliente")]
    public virtual Cliente? Cliente { get; set; }
    
    // La relación con Empleado ha sido removida.
    // Si se quisiera volver a agregar en el futuro, iría aquí:
    // public int IdEmpleado { get; set; }
    // [ForeignKey("IdEmpleado")]
    // public virtual Empleado? Empleado { get; set; }
    
    // Una factura tiene muchos detalles
    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    // Una factura puede tener varios pagos
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}