using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson; // Necesario para trabajar con JSON de Mongo
using MongoDB.Driver; // Necesario para conectar a Mongo
using SuperPOS.API.Data;
using SuperPOS.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace SuperPOS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _sqlContext;
        private readonly IMongoCollection<AuditLog> _auditCollection;

        // INYECCIÓN DE DEPENDENCIAS HÍBRIDA
        // Pedimos el contexto de SQL (AppDbContext) Y la base de datos de Mongo (IMongoDatabase)
        public ProductsController(AppDbContext sqlContext, IMongoDatabase mongoDatabase)
        {
            _sqlContext = sqlContext;

            // Conectamos a una colección llamada "AuditLogs".
            // Si no existe en Mongo, se creará sola la primera vez que guardemos algo.
            _auditCollection = mongoDatabase.GetCollection<AuditLog>("AuditLogs");
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _sqlContext.Products.ToListAsync();
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _sqlContext.Products.FindAsync(id);
            if (product == null) return NotFound();
            return product;
        }

        // POST: api/products
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            // 1. Guardar en SQL Server (La verdad oficial)
            _sqlContext.Products.Add(product);
            await _sqlContext.SaveChangesAsync();

            // 2. Guardar Log en MongoDB (La auditoría)
            // Esto ocurre tan rápido que el usuario ni lo nota.
            var log = new AuditLog
            {
                Action = "Created",
                EntityName = "Product",
                EntityId = product.Id, // Usamos el ID generado por SQL
                Timestamp = DateTime.UtcNow,
                // ¡Magia NoSQL! Guardamos el objeto producto entero como un JSON dentro del log
                // Así sabemos exactamente cómo lucía el producto cuando se creó.
                Changes = product.ToBsonDocument()
            };

            await _auditCollection.InsertOneAsync(log);

            return CreatedAtAction("GetProduct", new { id = product.Id }, product);
        }

        // DELETE: api/products/5
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _sqlContext.Products.FindAsync(id);
            if (product == null) return NotFound();

            // 1. Borrar de SQL Server
            _sqlContext.Products.Remove(product);
            await _sqlContext.SaveChangesAsync();

            // 2. Guardar Log en MongoDB
            var log = new AuditLog
            {
                Action = "Deleted",
                EntityName = "Product",
                EntityId = id,
                Timestamp = DateTime.UtcNow,
                // Guardamos una copia de lo que borramos (Backup instantáneo)
                Changes = product.ToBsonDocument()
            };

            await _auditCollection.InsertOneAsync(log);

            return NoContent();
        }
    }
}


/*
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperPOS.API.Data;
using SuperPOS.API.Models;

namespace SuperPOS.API.Controllers
{
    // La ruta será: https://localhost:xxxx/api/products
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        // INYECCIÓN DE DEPENDENCIAS:
        // No hacemos "new AppDbContext()". El servidor nos lo entrega listo en el constructor.
        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/products (Obtener todos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            // Usamos await/async para no congelar el servidor mientras busca en SQL
            return await _context.Products.ToListAsync();
        }

        // 2. GET: api/products/5 (Obtener uno por ID)
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(); // Retorna código 404
            }

            return product; // Retorna código 200 + el JSON
        }

        // 3. POST: api/products (Crear nuevo)
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Retorna código 201 (Created) y la ruta para ver el nuevo producto
            return CreatedAtAction("GetProduct", new { id = product.Id }, product);
        }

        // 4. DELETE: api/products/5 (Borrar)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent(); // Retorna 204 (Éxito sin contenido)
        }
    }
}
*/