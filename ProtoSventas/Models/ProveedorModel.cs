using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProtoSventas.Models;

public class Proveedor
{
    [Key]
    public int IdProveedor { get; set; }

    [Required]
    [StringLength(255)]
    public string? Nombre { get; set; }

    [StringLength(255)]
    public string? Contacto { get; set; }

    [StringLength(20)]
    public string? Telefono { get; set; }

    [EmailAddress]
    [StringLength(100)]
    public string? Email { get; set; }

    // --- Relaciones ---
    // Un proveedor puede suministrar muchos productos
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}