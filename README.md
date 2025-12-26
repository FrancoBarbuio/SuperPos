# SuperPOS - Sistema de Punto de Venta Fullstack

Sistema de gestión integral con arquitectura híbrida y persistencia políglota.

## Tecnologías

* **Desktop:** WPF (.NET 8) con patrón MVVM.
* **Backend:** ASP.NET Core 8 Web API.
* **Frontend Web:** React + Vite (SPA).
* **Base de Datos 1:** SQL Server (Entity Framework Core) para datos transaccionales.
* **Base de Datos 2:** MongoDB para Auditoría y Logs (NoSQL).
* **Seguridad:** Autenticación JWT (JSON Web Tokens).

## Arquitectura

El sistema implementa una arquitectura N-Capas donde la API actúa como orquestador central, sirviendo tanto al cliente de escritorio como a la web. Incluye estrategias de **Persistencia Políglota** para optimizar el rendimiento de logs masivos.

## Instalación

1. Clonar el repositorio.
2. Configurar `appsettings.json` con tus cadenas de conexión (SQL Server y MongoDB).
3. Ejecutar las migraciones de EF Core: `Update-Database`.
4. Iniciar el proyecto `SuperPOS.API` (Backend).

---
*Desarrollado por Franco Barbuio*
