using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using SuperPOS.API.Data;
using MongoDB.Driver;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar conexión a SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- CONFIGURACIÓN MONGODB ---
// Leemos la configuración del JSON
var mongoSettings = builder.Configuration.GetSection("MongoDbSettings");

// Registramos el Cliente de MongoDB como "Singleton" (Una sola instancia viva para toda la app)
// Es la recomendación oficial de MongoDB para alto rendimiento.
builder.Services.AddSingleton<IMongoClient>(sp =>
    new MongoClient(mongoSettings.GetValue<string>("ConnectionString")));

// Registramos la Base de Datos específica para que sea fácil de pedir
builder.Services.AddScoped<IMongoDatabase>(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(mongoSettings.GetValue<string>("DatabaseName")));
// -----------------------------

// 2. Configurar CORS (El permiso para React)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirReact",
        policy =>
        {
            policy.AllowAnyOrigin()  // Permitir entrada a TODOS (para desarrollo)
                  .AllowAnyHeader()  // Permitir cualquier encabezado
                  .AllowAnyMethod(); // Permitir GET, POST, PUT, DELETE
        });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

// --- CONFIGURACIÓN DE SWAGGER CON BOTÓN DE AUTORIZACIÓN ---
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SuperPOS.API", Version = "v1" });

    // 1. Definimos qué tipo de seguridad usa la API (Bearer Token)
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    // 2. Le decimos a Swagger que aplique esa seguridad a los endpoints protegidos
    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

// --- CONFIGURACIÓN JWT (SEGURIDAD) ---
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.ASCII.GetBytes(jwtSettings.GetValue<string>("Key"));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.GetValue<string>("Issuer"),
        ValidateAudience = true,
        ValidAudience = jwtSettings.GetValue<string>("Audience")
    };
});

var app = builder.Build();

// --- ZONA DE MIDDLEWARE (El orden aquí es SAGRADO) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 3. Activar CORS (Debe ir ANTES de Authorization y MapControllers)
app.UseCors("PermitirReact");

// --- ¡IMPORTANTE! EL ORDEN ES VITAL ---
app.UseAuthentication(); // 1. ¿Quién eres? 

app.UseAuthorization();  // 2. ¿Tienes permiso? 
//app.UseAuthorization();

app.MapControllers();

app.UseDefaultFiles(); // Busca index.html por defecto
app.UseStaticFiles();  // Permite servir archivos de la carpeta wwwroot
app.MapFallbackToFile("index.html"); // Si la ruta no es de API, entrega la web (para React Router)

app.Run();