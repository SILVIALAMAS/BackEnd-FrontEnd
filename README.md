🎬 TicketSystem2 — Cineplex | Sistema de Reservas de Entradas

Sistema web de reservas de entradas para cine y eventos, desarrollado con ASP.NET Core 8, C#, Entity Framework Core, SQL Server y tecnologías web.

El proyecto permite gestionar el proceso de reserva de entradas mediante una API REST y una interfaz de usuario independiente, integrando persistencia de datos, validaciones y administración de reservas.

Desarrollado como proyecto de aprendizaje y práctica de desarrollo de aplicaciones web, aplicando conceptos de arquitectura de software, separación de responsabilidades y principios SOLID.

---

🎯 Objetivo del proyecto

Desarrollar una aplicación web que permita administrar reservas de entradas para películas y eventos, ofreciendo una experiencia de usuario sencilla y una estructura backend organizada.

El sistema integra una API REST con una interfaz frontend que consume sus servicios para realizar las operaciones correspondientes.

✨ Funcionalidades principales

- Listado de películas y eventos disponibles.
- Selección de asientos y cantidad de entradas.
- Gestión de reservas.
- Confirmación y cancelación de reservas.
- Temporizador de sesión para mantener activa una reserva durante un período limitado.
- Auditoría de cambios y registro de transacciones.
- Comunicación entre frontend y backend mediante API REST.
- Configuración de CORS para permitir la comunicación entre aplicaciones separadas.

🛠️ Tecnologías utilizadas

Área| Tecnologías
Backend| C#, ASP.NET Core Web API, .NET 8
ORM| Entity Framework Core
Base de datos| SQL Server / LocalDB
Frontend| HTML5, CSS3, JavaScript
Framework visual| Bootstrap 5
Arquitectura| Clean Architecture
Principios de diseño| SOLID
Herramientas| Visual Studio, VS Code, Swagger

🏗️ Arquitectura del proyecto

El proyecto utiliza una organización por capas, buscando separar las responsabilidades de la aplicación y facilitar su mantenimiento.

- Domain: entidades y reglas centrales del dominio.
- Application: lógica y casos de uso de la aplicación.
- Infrastructure: persistencia, repositorios y acceso a datos.
- API: configuración, exposición de endpoints y comunicación con el exterior.
- Frontend: interfaz de usuario desarrollada con tecnologías web.

📁 Estructura de carpetas

TicketSystem2.Api/
│
├── FrontEnd/
│   ├── index.html
│   ├── css/
│   │   └── styles.css
│   └── js/
│       ├── api.js
│       └── app.js
│
├── Application/
│
├── Domain/
│
├── Infrastructure/
│
├── Program.cs
├── appsettings.json
└── .gitignore

⚙️ Instalación y ejecución

Requisitos previos

- Visual Studio 2022 o superior.
- .NET 8 SDK.
- SQL Server o SQL Server LocalDB.
- Entity Framework Core Tools.
- Visual Studio Code y Live Server (para ejecutar el frontend, si se utiliza esta modalidad).

1. Obtener el proyecto

Clonar el repositorio:

git clone https://github.com/SILVIALAMAS/BackEnd-FrontEnd.git

Abrir la solución o el proyecto backend en Visual Studio.

2. Configurar la base de datos

Verificar la cadena de conexión en "appsettings.json" y configurar SQL Server o LocalDB.

Desde la consola del Administrador de paquetes NuGet, ejecutar:

Update-Database

Este comando aplica las migraciones existentes y crea o actualiza la base de datos.

3. Ejecutar el backend

- Restaurar los paquetes NuGet.
- Compilar el proyecto.
- Ejecutar la aplicación desde Visual Studio utilizando F5.

La API quedará disponible según la configuración local del proyecto.

4. Ejecutar el frontend

Abrir la carpeta "FrontEnd" en Visual Studio Code.

Ejecutar "index.html" utilizando la extensión Live Server.

Es necesario que el backend esté en funcionamiento para que las solicitudes a la API puedan procesarse correctamente.

5. Probar la API con Swagger

Con el backend iniciado, acceder a:

https://localhost:7239/swagger/index.html

La dirección corresponde a la configuración local indicada para este proyecto.

---

🧠 Conceptos aplicados

- Desarrollo de servicios web mediante ASP.NET Core Web API.
- Separación de responsabilidades por capas.
- Persistencia de datos mediante Entity Framework Core.
- Operaciones sobre bases de datos SQL Server.
- Comunicación frontend-backend mediante solicitudes HTTP.
- Organización del código y aplicación de principios SOLID.
- Gestión de reservas y registro de operaciones.

👩‍💻 Autora

Silvia Lamas

Analista Programadora | Full Stack Developer

- GitHub: "SILVIALAMAS" (https://github.com/SILVIALAMAS)
- LinkedIn: "Perfil profesional" (https://www.linkedin.com/in/silvia-lamas-90a6b9229/)
- Email: sillamas82@gmail.com

---

⭐ Proyecto de aprendizaje y práctica de desarrollo de aplicaciones web — 2026.
