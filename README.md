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

## Funcionalidades

- **Categorías:** crear, listar, editar, ver detalle y eliminar.
- **Productos:** CRUD con búsqueda por nombre, categoría, precio, stock y stock mínimo. El nombre no se puede repetir y no se elimina un producto que aparece en ventas.
- **Clientes:** CRUD con todos los campos obligatorios (nombre, cédula o RNC, teléfono, correo y dirección). No se elimina un cliente que tiene ventas.
- **Ventas:** nueva venta con varios productos, validación de stock, total calculado y descuento automático del inventario dentro de una transacción.
- **Facturas:** se generan solas al confirmar la venta, con número correlativo (`FAC-000001`) y una vista profesional lista para imprimir con los datos del negocio.
- **Anulación (parte opcional):** al anular una factura se marcan como anuladas la factura y la venta, con su fecha, y el stock vuelve al inventario.
- **Reportes (parte opcional):** ventas por rango de fechas (con total vendido), productos con poco stock y los 10 productos más vendidos. Las ventas anuladas no se cuentan. Se accede desde el menú "Reportes".

Los datos del negocio que salen en la factura se configuran en `PuntoVenta.Web/appsettings.json`, sección `Negocio`.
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

| Integrante | Responsabilidad |
|---|---|
| Axel Novas | Módulo 1: arquitectura e infraestructura (Onion, EF Core, migraciones, repositorios, UnitOfWork, DI). Integración de la factura con las ventas, anulación de facturas y diseño visual |
| Pedro Isaias Payano Mieses | Módulo 2: Categorías y Productos |
| Aimee Michel Mejia De Jesus | Clientes y Factura (CRUD de clientes, número correlativo e impresión) |
| Branley Alberto Santana De Peña | Módulo 3: Ventas |