# 🐾 El Huerfanito · Blazor

Sistema para gestionar las **mascotas en adopción** de El Huerfanito: permite registrar los tipos de mascota (perro, gato…) y cada mascota con su edad y su estado de adopción.

Es una **API REST** en ASP.NET Core con un **frontend en Blazor WebAssembly**, y las dos partes comparten las mismas entidades. La API está publicada en **Azure App Service** con base de datos en Azure SQL.

## Qué hace

- **Tipos de mascota:** listar, crear, editar y eliminar.
- **Mascotas:** listar, crear, editar y eliminar, con nombre, edad, tipo y estado (`Disponible` por defecto).
- **Migraciones automáticas:** al arrancar, la API crea o actualiza la base de datos.
- **Swagger** para probar la API en desarrollo.

## Estructura

```
HuerfanitoControlador   Biblioteca de clases: entidades compartidas (Mascota, TipoMascota)
        ▲                       ▲
        │                       │
HuerfanitoBack                HuerfanitoFront
API REST · EF Core            Blazor WebAssembly
SQL Server · Swagger          consume la API con HttpClient (patrón repositorio)
```

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/TipoMascotas` | Lista los tipos de mascota |
| `GET` | `/api/TipoMascotas/{id}` | Obtiene un tipo |
| `POST` | `/api/TipoMascotas` | Crea un tipo |
| `PUT` | `/api/TipoMascotas/{id}` | Actualiza un tipo |
| `DELETE` | `/api/TipoMascotas/{id}` | Elimina un tipo |
| `GET` | `/api/Mascotas` | Lista las mascotas |
| `GET` | `/api/Mascotas/{id}` | Obtiene una mascota |
| `POST` | `/api/Mascotas` | Crea una mascota |
| `PUT` | `/api/Mascotas/{id}` | Actualiza una mascota |
| `DELETE` | `/api/Mascotas/{id}` | Elimina una mascota |

## Stack

| | |
|---|---|
| Backend | ASP.NET Core Web API · .NET 10 |
| Frontend | Blazor WebAssembly · .NET 10 |
| Datos | Entity Framework Core 10 · SQL Server |
| Documentación | Swagger (Swashbuckle) |
| Nube | Azure App Service + Azure SQL Database |

## Cómo ejecutarlo en local

**Requisitos:** [.NET 10 SDK](https://dotnet.microsoft.com/download) y SQL Server LocalDB (viene con Visual Studio).

```bash
git clone https://github.com/FajardoDaniel07/ElHuerfanitoBlazor.git
cd ElHuerfanitoBlazor
```

**1. Levanta la API**

```bash
dotnet run --project HuerfanitoBack --launch-profile https
```

Swagger queda en `https://localhost:7262/swagger`. La base `HuerfanitoDB` se crea sola en LocalDB.

**2. Apunta el frontend a tu API local**

Por defecto, `HuerfanitoFront/Program.cs` consume la API publicada en Azure. Para trabajar en local, cambia la `BaseAddress`:

```csharp
BaseAddress = new Uri("https://localhost:7262/")
```

**3. Levanta el frontend** (en otra terminal)

```bash
dotnet run --project HuerfanitoFront --launch-profile https
```

Abre `https://localhost:7083`.

---

Hecho por [Daniel Fajardo](https://github.com/FajardoDaniel07).
