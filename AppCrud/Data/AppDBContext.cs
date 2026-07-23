

using AppCrud.Models;
using Microsoft.EntityFrameworkCore;

namespace AppCrud.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
            
        }

        public DbSet<Empleado> Empleados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la entidad Empleado
            modelBuilder.Entity<Empleado>(tb =>
            {
                tb.HasKey(e => e.IdEmpleado); // Clave primaria
                tb.Property(e => e.IdEmpleado).UseIdentityColumn().ValueGeneratedOnAdd(); // Generación automática del Id
                tb.Property(e => e.NombreCompleto).IsRequired().HasMaxLength(50);
                //tb.Property(e => e.Correo).IsRequired().HasMaxLength(50);
                //tb.Property(e => e.FechaContrato).IsRequired();
                //tb.Property(e => e.Activo).IsRequired();
            });

            modelBuilder.Entity<Empleado>().ToTable("Empleado"); // Nombre de la tabla en la base de datos


        }

    }
}
