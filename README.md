# Sistema de Gestión de Vikingos (Valhalla)

Proyecto desarrollado como parte de la prueba técnica. Consiste en una **API REST** en .NET y un **cliente Blazor WebAssembly** para gestionar guerreros que aspiran al Valhalla.

## Requisitos previos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

Para comprobar que está instalado:

```bash
dotnet --version
```

## Estructura del proyecto

He organizado la solución en capas:

```
src/
├── Valhalla.API/           # API REST
├── Valhalla.BlazorWasm/    # Cliente Blazor WebAssembly
├── Valhalla.Application/  # Casos de uso y servicios de aplicación
├── Valhalla.Domain/       # Entidades y lógica de dominio
└── Valhalla.Infrastructure/ # Repositorios y acceso a datos
```

## Cómo ejecutar la aplicación

Hay que levantar la API y el cliente por separado (dos terminales).

### 1. Clonar y restaurar (solo la primera vez)

```bash
git clone <url-del-repositorio>
cd PruebaTecnicaSantiagoValencia
dotnet restore
```

### 2. Terminal 1: API

```bash
cd PruebaTecnicaSantiagoValencia
dotnet run --project src/Valhalla.API/Valhalla.API.csproj
```

La API queda en **http://localhost:5001**.  
Documentación OpenAPI: **http://localhost:5001/scalar/v1**.

### 3. Terminal 2: Cliente Blazor

En **otra terminal**, desde la raíz del repositorio:

```bash
cd PruebaTecnicaSantiagoValencia
dotnet run --project src/Valhalla.BlazorWasm/Valhalla.BlazorWasm.csproj
```

La interfaz se abre en **http://localhost:5002**.

### URLs de referencia

| Aplicación | URL |
|------------|-----|
| **API** | http://localhost:5001 |
| **Blazor (interfaz)** | http://localhost:5002 |

## Configuración

La URL de la API que usa el cliente Blazor está en `src/Valhalla.BlazorWasm/appsettings.json` (clave `ApiBaseUrl`). Por defecto es `http://localhost:5001`. Si en tu entorno la API corre en otro puerto u host, cambia ese valor y reinicia el proyecto Blazor.

## Problemas frecuentes

### "Address already in use"

Si el puerto 5001 (u otro) ya está en uso, puedes liberarlo. En macOS/Linux, para el 5001:

```bash
lsof -ti:5001 | xargs kill -9
```

Luego vuelve a ejecutar la API.

### Error "Failed to fetch" en Blazor

- Comprueba que la **API esté en ejecución** en http://localhost:5001.
- Revisa que en `src/Valhalla.BlazorWasm/appsettings.json` el `ApiBaseUrl` coincida con la URL donde corre la API.
- Reinicia el proyecto Blazor y recarga la página (o refresco forzado: **Cmd+Shift+R** en macOS).

---

Cualquier duda sobre el proyecto o la ejecución, quedo atento.
