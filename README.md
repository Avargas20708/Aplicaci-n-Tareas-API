# Gestor de tareas - API

Aplicación de gestión de tareas con una API ASP.NET Core (.NET 8), persistencia SQLite y un cliente web en HTML, CSS y JavaScript.

## Requisitos

- .NET 8 SDK
- Acceso a NuGet para restaurar Entity Framework Core SQLite

## Configuración

El token de acceso no se guarda en el repositorio. Antes de iniciar la aplicación, configure `ApiSecurity__Token` con un valor privado de al menos 16 caracteres.

En PowerShell:

```powershell
$env:ApiSecurity__Token = "reemplace-con-un-token-privado-de-al-menos-16-caracteres"
dotnet run --project Proyecto/API_VargasAnaCarolina/API_VargasAnaCarolina.csproj
```

La aplicación publica el cliente y la API en el mismo origen. Abra la dirección local indicada por `dotnet run` y escriba el mismo token en el formulario de acceso.

La cadena de conexión se puede cambiar mediante `ConnectionStrings__TasksConnection`. De forma predeterminada, SQLite usa `tareas.db`.

## Compilar

```powershell
dotnet build Proyecto/API_VargasAnaCarolina/API_VargasAnaCarolina.csproj
```

No comparta tokens reales ni los agregue a `appsettings.json` o al control de versiones.
