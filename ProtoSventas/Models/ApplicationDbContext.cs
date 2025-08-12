namespace ProtoSventas.Models;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Producto> Productos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Proveedor> Proveedores { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    // La siguiente línea ha sido eliminada:
    // public DbSet<Empleado> Empleados { get; set; } 
    public DbSet<Factura> Facturas { get; set; }
    public DbSet<DetalleFactura> DetallesFactura { get; set; }
    public DbSet<Pago> Pagos { get; set; }
    public DbSet<MetodoPago> MetodosPago { get; set; }
}