# PorciGest

ASP.NET Core 8 MVC + EF Core + PostgreSQL + Identity (roles). Responsive con Bootstrap 5.

## Puesta en marcha (Visual Studio 2022)
1. Instalar PostgreSQL y crear la base `porcigest` (pgAdmin: clic derecho en Databases > Create).
2. Editar `ConnectionStrings:Default` en `appsettings.json` con tu clave.
3. Abrir la solución. Herramientas > Administrador de paquetes NuGet > Consola, y ejecutar:
   `Add-Migration Inicial`
   (al ejecutar la app se aplican las migraciones y se crean roles + usuario admin)
4. F5. Ingresar con `admin@porcigest.local` / `Admin123!` y cambiar la clave.

## Agregar un módulo nuevo
Clic derecho en Controllers > Agregar > Nuevo elemento con scaffolding > Controlador MVC con vistas que usan Entity Framework.
Modelo: Producto, EventoSanitario, Costo, Racion, Servicio o Alerta. Contexto: AppDbContext.
Luego añadir `[Authorize(Roles = ...)]` a la clase del controlador.
