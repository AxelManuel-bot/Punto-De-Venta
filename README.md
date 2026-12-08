# Punto de Venta - Ferretería La Fragancia

Sistema de punto de venta desarrollado como proyecto final de la asignatura **Desarrollo con .NET** (ITLA).

## Tecnologías

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core 10 (Code First)
- SQL Server / SQL Server Express
- Arquitectura Onion (4 proyectos)
- Inyección de dependencias (Scoped)

## Arquitectura

| Proyecto | Responsabilidad | Referencias |
|---|---|---|
| `PuntoVenta.Domain` | Entidades e interfaces de repositorios | Ninguna |
| `PuntoVenta.Application` | Servicios, ViewModels y lógica de negocio | Domain |
| `PuntoVenta.Infrastructure` | DbContext, configuraciones EF, repositorios, migraciones y datos iniciales | Application, Domain |
| `PuntoVenta.Web` | Controladores y vistas MVC | Application, Infrastructure |

Los controladores no acceden al `DbContext`; trabajan solo con servicios de la capa Application.

## Requisitos

- Visual Studio 2026 (necesario para net10.0)
- .NET 10 SDK
- SQL Server o SQL Server Express (instancia `SQLEXPRESS`)
- Herramienta de EF Core:

```
dotnet tool install --global dotnet-ef --version 10.0.15
```

## Cómo ejecutar el proyecto

1. Clonar el repositorio:

```
git clone https://github.com/AxelManuel-bot/Punto-De-Venta.git
cd Punto-De-Venta
```

2. Revisar la cadena de conexión en `PuntoVenta.Web/appsettings.json`. Por defecto usa SQL Server Express local:

```
Server=localhost\SQLEXPRESS;Database=FerreteriaLaFragancia;Trusted_Connection=True;TrustServerCertificate=True
```

Si tu instancia tiene otro nombre, cambia `localhost\\SQLEXPRESS` en el archivo.

3. Crear la base de datos y cargar los datos iniciales:

```
dotnet ef database update -p PuntoVenta.Infrastructure -s PuntoVenta.Web
```

4. Ejecutar la aplicación:

```
dotnet run --project PuntoVenta.Web
```

5. Abrir en el navegador la dirección que muestra la consola (por ejemplo `http://localhost:5119`).

## Datos iniciales (seed)

Al aplicar la migración se cargan automáticamente:

- 6 categorías
- 17 productos (uno con stock bajo para pruebas)
- 3 clientes, incluido "Consumidor final"

## Datos de la empresa

- Nombre: Ferretería La Fragancia
- RNC: 123456789
- Dirección: Calle Principal #1
- Teléfono: 809-555-0100

## Solución de problemas

- **Windows bloquea un archivo `.dll`** (error "Una directiva de Control de aplicaciones bloqueó este archivo"): ocurre con Control Inteligente de Aplicaciones activado en Windows 11. Debe desactivarse en Seguridad de Windows > Control de aplicaciones y del navegador.
- **No conecta a SQL Server**: verifica que el servicio `SQL Server (SQLEXPRESS)` esté en ejecución y que el nombre de la instancia coincida con la cadena de conexión.

## Integrantes

- Axel Novas (Módulo 1: arquitectura e infraestructura)
- Pedro Isaias Payano Mieses (Modulo 2: Categorías y Productos (rama feature/catalogos))
- Aimee Michel Mejia De Jesus
- Branley Alberto Santana De Peña
