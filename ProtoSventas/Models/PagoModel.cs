using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProtoSventas.Models;

public class Pago
{
    [Key]
    public int IdPago { get; set; }

    [Required]
    [Column(TypeName = "decimal(10, 2)")]
    public decimal Monto { get; set; }

    [Required]
    public DateTime FechaPago { get; set; }

    // --- Relaciones ---
    
    // Foreign Key para Factura
    public int IdFactura { get; set; }
    [ForeignKey("IdFactura")]
    public virtual Factura? Factura { get; set; }

    // Foreign Key para MetodoPago
    public int IdMetodoPago { get; set; }
    [ForeignKey("IdMetodoPago")]
    public virtual MetodoPago? MetodoPago { get; set; }
}