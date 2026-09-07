## LEERME EN CODIGO. SE VERA MEJOR LA ESTRUCTURA DEL PROYECTO---GRACIAS!!!
## TicketSystem2-Sistema de Reservas de Entradas

Proyecto completo de sistema de reservas de entradas para cine /eventos , desarrollado con 
. NET 8 +C#+HTML+CSS+JS+SQL Server, con arquitectura limpia y patrones de diseño.

## TECNOLOGIAS
Backend: ASP.NET Core Web API (.NET 8), C#, Entity Framework Core, SQL Server
Base de Datos: SQL Server/LocalDB con Entity Framework Core
Frontend: HTML, CSS, JavaScript (vanilla sin frameworks), Bootstrap 5
Arquitectura: Arquitectura limpia (Clean Architecture) con separación de capas y principios SOLID
(Domain, Application, Infrastructure, Presentation)

## ESTRUCTURA DEL PROYECTO

TicketSystem2.Api/
|----FrontEnd/ #Interfaz de usuario (HTML, CSS, JS)
|    |----index.html #Página principal de la aplicación
|    |----css/
|    |     |----styles.css #Estilos CSS para la interfaz de usuario
|    |-----js/
|          |---api.js #Archivo JavaScript para manejar las llamadas a la API
|          |---app.js #Archivo JavaScript principal para la lógica de la interfaz de usuario
|----Application/ #Capa de aplicación (lógica de negocio)
|----Domain/ #Capa de dominio (entidades y lógica de negocio)
|----Infrastructure/ #Capa de infraestructura (acceso a datos, servicios externos)Persistencia y repositorios
|----Program.cs #Archivo principal de configuración y arranque de la aplicación
|----appsettings.json #Archivo de configuración de la aplicación y cadena de conexión.
|----.gitignore #Archivo para ignorar archivos y carpetas en el control de versiones por git.


## COMO EJECUTAR EL PROYECTO
1. Backend: Abrir el proyecto en Visual Studio 2022 o superior, restaurar los paquetes NuGet y ejecutar la aplicación. Esto iniciará el servidor web y la API RESTful.F5
2. Base de Datos: Asegúrate de tener SQL Server o LocalDB instalado y configurado. La cadena de conexión se encuentra en el archivo appsettings.json.
"Update-Database" en la consola del Administrador de paquetes NuGet para crear la base de datos y las tablas necesarias.
3. Frontend: Abrir el archivo index.html en un navegador web para acceder a la interfaz de usuario. Asegúrate de que el backend esté en ejecución para que las llamadas a la API funcionen correctamente.
Abrir FrontEnd/index.html en VS Code -->Live server (go live).
4.Swagger: https://localhost:7239/swagger/index.html para probar los endpoints de la API RESTful.

## FUNCIONALIDADES:
Listado de eventos y películas disponibles para reserva.
Selección de asientos y cantidad de entradas.
Temporizador de sesión para mantener la reserva activa por un tiempo limitado.
Confirmar/cancelar reservas.
Auditoria de cambios y registro de transacciones.
CORS configurado para frontend separado del backend.

---------------------------------------------
## DESARROLLADO COMO PROYECTO DE APRENDIZAJE Y PRÁCTICA DE DESARROLLO DE APLICACIONES WEB CON .NET 8, C#, HTML, CSS, JS Y SQL SERVER.
------------2026-------------------------------------


