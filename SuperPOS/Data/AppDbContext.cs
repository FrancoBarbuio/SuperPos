using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SuperPOS.Models;

namespace SuperPOS.Data
{
    // Esta clase es el puente entre tu código C# y SQL Server.
    public class AppDbContext : DbContext
    {
        // Esto le dice a EF Core: "Quiero una tabla llamada 'Products' basada en la clase 'Product'"
        public DbSet<Product> Products { get; set; }

        // Configuración de la conexión
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Cadena de conexión:
            // Server=. (Tu PC local)
            // Database=SuperPOS_DB (Nombre de la base de datos que se creará sola)
            // Trusted_Connection=True (Usar tu usuario de Windows)
            // TrustServerCertificate=True (Ignorar errores de certificado SSL local)
            optionsBuilder.UseSqlServer("Server=.;Database=SuperPOS_DB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
