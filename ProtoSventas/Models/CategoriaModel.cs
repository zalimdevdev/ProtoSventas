using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProtoSventas.Models;

public class Categoria
{
    [Key]
    public int IdCategoria { get; set; }

    [Required]
//    [StringLength(100)]
    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    // --- Relaciones ---
    // Una categoría puede tener muchos productos
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}