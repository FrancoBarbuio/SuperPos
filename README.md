# SuperPOS - Enterprise POS System

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![React](https://img.shields.io/badge/React-20232A?style=for-the-badge&logo=react&logoColor=61DAFB)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![MongoDB](https://img.shields.io/badge/MongoDB-47A248?style=for-the-badge&logo=mongodb&logoColor=white)

# SuperPOS: Enterprise Point of Sale System

SuperPOS es una solución de gestión integral diseñada bajo una Arquitectura N-Capas que combina la potencia de aplicaciones nativas de escritorio con la flexibilidad de una administración web moderna. El sistema destaca por su enfoque en la Persistencia Políglota, utilizando diferentes motores de base de datos según la naturaleza del dato.

## 🏗️ Arquitectura y Decisiones Técnicas
El sistema se divide en tres frentes coordinados por una Web API centralizada:
* Backend Orquestador (.NET 8): Centraliza la lógica de negocio y la seguridad. Implementa el patrón Singleton para la conexión a MongoDB, optimizando el rendimiento en entornos de alta concurrencia.
* Desktop Client (WPF): Orientado a la operación de venta rápida. Implementa el patrón MVVM y utiliza ObservableCollections para una reactividad fluida en la interfaz de usuario.
* Admin Web (React 19 + Vite): Panel de administración remoto. Utiliza Vite para un desarrollo ultra-rápido y una gestión de estados basada en Hooks.

## 💾 Persistencia Políglota (The Senior Edge)
Una de las características clave de SuperPOS es el uso estratégico de bases de datos:
* SQL Server (Relacional): Gestiona los datos transaccionales críticos (Productos, Ventas, Usuarios) garantizando cumplimiento ACID mediante Entity Framework Core.
* MongoDB (NoSQL): Utilizado exclusivamente para el Audit Log. Al usar BsonDocument, el sistema permite registrar cambios en los productos de forma flexible, sin necesidad de esquemas rígidos, facilitando la auditoría masiva sin impactar el rendimiento de la DB principal.

## 🔐 Seguridad y Documentación
* Autenticación JWT: La API está protegida mediante JSON Web Tokens. Se implementó un esquema de seguridad donde solo los usuarios autenticados pueden realizar operaciones críticas (POST/DELETE) desde el frontend.
* Swagger interactivo: La documentación de la API incluye una definición de seguridad Bearer, permitiendo probar endpoints protegidos directamente desde el navegador.

## 🛠️ Stack Tecnológico

* **Desktop:** C#, WPF, MVVM Pattern, SQL Server Local
* **Backend:** ASP.NET Core 8, EF Core, MongoDB Driver, JWT Authentication
* **Frontend Web:** React 19, Vite, Fetch API, CSS Moderno
* **Base de Datos 1:** SQL Server (Entity Framework Core) para datos transaccionales.
* **Base de Datos 2:** MongoDB para Auditoría y Logs (NoSQL).
* **Seguridad:** Autenticación JWT (JSON Web Tokens).

## 🚀 Guía de Inicio Rápido
1. Configuración de Infraestructura: Asegúrate de tener instancias activas de SQL Server y MongoDB. Configura las credenciales en el appsettings.json de la API.
2. Preparación de DB: Ejecuta las migraciones en la carpeta de la API.
   ```bash
   dotnet ef database update
   ```
3. Ejecución: Inicia la API para habilitar los servicios. El frontend web detectará automáticamente si el entorno es de desarrollo para ajustar las URLs de conexión.
