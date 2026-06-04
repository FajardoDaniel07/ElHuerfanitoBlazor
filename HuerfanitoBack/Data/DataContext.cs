using Microsoft.EntityFrameworkCore;
using HuerfanitoControlador.Entidades;

namespace HuerfanitoBack.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }

        public DbSet<Mascota> Mascotas { get; set; }

        public DbSet<TipoMascota> TiposMascota { get; set; }
    }
}
