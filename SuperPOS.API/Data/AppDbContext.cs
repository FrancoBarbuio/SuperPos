using Microsoft.EntityFrameworkCore;
using SuperPOS.API.Models;

namespace SuperPOS.API.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor Especial para Web API
        // Recibe las "Opciones" (como la cadena de conexión) desde la configuración del servidor
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}