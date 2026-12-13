# Gestor de Servicios para Técnicos de Refrigeración

Sistema web para la gestión y administración de servicios técnicos de refrigeración. Permite organizar clientes, técnicos, equipos, reparaciones y visitas, centralizando la información en una base de datos.

## Descripción del proyecto

El **Gestor de Servicios para Técnicos de Refrigeración** es una aplicación desarrollada para facilitar el control de las operaciones de un negocio dedicado a ofrecer servicios de refrigeración.

El sistema permite registrar clientes y sus equipos, asignar técnicos a los servicios, documentar diagnósticos, controlar costos y dar seguimiento a las visitas realizadas.

El proyecto fue desarrollado aplicando principios de **Programación Orientada a Objetos (POO)** y una arquitectura dividida en capas.

## Funcionalidades principales

- **Gestión de clientes:** registro, consulta, modificación y eliminación de clientes.
- **Gestión de técnicos:** administración de técnicos y sus especialidades.
- **Gestión de equipos:** registro de equipos asociados a los clientes.
- **Gestión de servicios:** creación y seguimiento de reparaciones, diagnósticos, costos y estados.
- **Gestión de visitas:** registro de visitas relacionadas con los servicios técnicos.
- **Panel principal:** acceso a los módulos del sistema desde una interfaz web.

## Tecnologías utilizadas

### Backend
- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server

### Frontend
- React
- JavaScript
- Vite
- CSS
- Lucide React

### Herramientas
- Visual Studio Code
- Git
- GitHub
- SQL Server Management Studio

## Arquitectura del proyecto

El sistema utiliza una arquitectura por capas para separar las responsabilidades y facilitar el mantenimiento del código.

```text
GestorRefrigeracion/
│
├── GestorRefrigeracion.Modelos/
│   └── Entidades y clases del sistema
│
├── GestorRefrigeracion.Datos/
│   └── Acceso a datos y Entity Framework Core
│
├── GestorRefrigeracion.Negocio/
│   └── Lógica y reglas de negocio
│
├── GestorRefrigeracion.API/
│   └── Controladores y servicios de la API
│
└── GestorRefrigeracion.Frontend/
    └── Aplicación web desarrollada con React
```

### Flujo de comunicación

```text
Frontend (React)
       │
       ▼
Backend (ASP.NET Core API)
       │
       ▼
Capa de Negocio
       │
       ▼
Capa de Datos
       │
       ▼
Base de datos (SQL Server)
```

## Aplicación de POO

Durante el desarrollo se implementaron diferentes conceptos de Programación Orientada a Objetos:

- **Herencia:** las clases `Cliente` y `Tecnico` heredan de la clase `Persona`.
- **Abstracción:** `Persona` se implementa como una clase abstracta.
- **Polimorfismo:** se utiliza la sobrescritura del método `ObtenerTipoPersona()`.
- **Sobrecarga:** la clase `Servicio` implementa distintas versiones del método `CalcularCosto()`.

## Requisitos previos

Para ejecutar el proyecto se necesita:

- .NET SDK 10.
- Node.js y npm.
- Microsoft SQL Server.
- Visual Studio Code u otro editor compatible.

## Instalación y ejecución

### 1. Clonar el repositorio

```bash
git clone URL_DEL_REPOSITORIO
```

Entrar en la carpeta del proyecto:

```bash
cd GestorRefrigeracion
```

### 2. Configurar la base de datos

Verificar que SQL Server esté instalado y funcionando.

Configurar la cadena de conexión en el archivo de configuración del backend (`appsettings.json`), utilizando los datos correspondientes a la instancia local de SQL Server.

Ejemplo:

```json
"ConnectionStrings": {
  "ConexionSQL": "Server=localhost;Database=GestorRefrigeracionDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True"
}
```

> La clave de conexión debe coincidir con el nombre utilizado en la configuración del proyecto.

Si la base de datos todavía no existe, aplicar las migraciones de Entity Framework Core desde el proyecto correspondiente.

### 3. Ejecutar el backend

Desde la carpeta raíz del proyecto:

```bash
dotnet restore
dotnet build
dotnet run --project GestorRefrigeracion.API
```

La API estará disponible en la dirección local indicada por ASP.NET Core al iniciar la aplicación.

Si Swagger está habilitado, se puede acceder a su documentación desde la ruta `/swagger`.

### 4. Ejecutar el frontend

Abrir otra terminal y ejecutar:

```bash
cd GestorRefrigeracion.Frontend
npm install
npm run dev
```

Vite iniciará el frontend y mostrará en la terminal la dirección local para acceder a la aplicación.

## Módulos del sistema

| Módulo | Descripción |
|---|---|
| Clientes | Administración de clientes. |
| Técnicos | Administración de técnicos. |
| Equipos | Registro de equipos de refrigeración. |
| Servicios | Control de reparaciones y diagnósticos. |
| Visitas | Seguimiento de visitas técnicas. |

## Objetivo académico

Este proyecto tiene como finalidad aplicar los conocimientos adquiridos en programación y desarrollo de software, incluyendo:

- Programación Orientada a Objetos.
- Desarrollo de aplicaciones con C#.
- Diseño y conexión de bases de datos.
- Desarrollo de API REST.
- Separación de responsabilidades mediante capas.
- Integración de tecnologías frontend y backend.

## Autor

**Carlos Gabriel Mella Cáceres**

Proyecto académico desarrollado como parte de la formación en desarrollo de software.

---

**Gestor de Servicios para Técnicos de Refrigeración**  
*Organización, seguimiento y control de servicios técnicos en un solo lugar.*
