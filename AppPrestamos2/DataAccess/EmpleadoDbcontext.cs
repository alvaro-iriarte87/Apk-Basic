using AppPrestamos2.Modelos;
using AppPrestamos2.Utilidades;
using Microsoft.EntityFrameworkCore;

namespace AppPrestamos2.DataAccess
{
    public class EmpleadoDbcontext : DbContext
    {

        public DbSet<Empleado> Empleados { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string conexionDB = $"Filename={ConexionDB.DevolverRuta("empleados.db")}";
            optionsBuilder.UseSqlite(conexionDB);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Empleado>( entity =>
            {
                entity.HasKey(col => col.idEmpleado);
                entity.Property(col => col.idEmpleado).IsRequired().ValueGeneratedOnAdd();
            } );
        }
    }
}
