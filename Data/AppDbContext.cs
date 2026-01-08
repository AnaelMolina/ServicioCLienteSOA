using Microsoft.EntityFrameworkCore;
using ServicioClientesSOA.Models;

namespace ServicioClientesSOA.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<TipoProducto> TiposProducto { get; set; }
    public DbSet<Producto> Productos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Cliente
        modelBuilder.Entity<Cliente>().ToTable("clientes");
        modelBuilder.Entity<Cliente>().Property(c => c.Id).HasColumnName("id");
        modelBuilder.Entity<Cliente>().Property(c => c.Cedula).HasColumnName("cedula");
        modelBuilder.Entity<Cliente>().Property(c => c.Nombres).HasColumnName("nombres");
        modelBuilder.Entity<Cliente>().Property(c => c.Apellidos).HasColumnName("apellidos");
        modelBuilder.Entity<Cliente>().Property(c => c.Email).HasColumnName("email");

        // TipoProducto
        modelBuilder.Entity<TipoProducto>().ToTable("tipo_producto");
        modelBuilder.Entity<TipoProducto>().Property(t => t.Id).HasColumnName("id");
        modelBuilder.Entity<TipoProducto>().Property(t => t.Tipo).HasColumnName("tipo");

        // Producto
        modelBuilder.Entity<Producto>().ToTable("producto");
        modelBuilder.Entity<Producto>().Property(p => p.Id).HasColumnName("id");
        modelBuilder.Entity<Producto>().Property(p => p.IdTipo).HasColumnName("id_tipo");
        modelBuilder.Entity<Producto>().Property(p => p.Descripcion).HasColumnName("descripcion");
        modelBuilder.Entity<Producto>().Property(p => p.Valor).HasColumnName("valor");
        modelBuilder.Entity<Producto>().Property(p => p.Costo).HasColumnName("costo");
    }
}
