# ✅ PrivateTodoList

Este repositorio contiene una aplicación en C# para gestionar listas de tareas (TODO) de forma privada.

---

## 📋 Funcionalidades
- Crear, leer, actualizar y eliminar tareas (CRUD).
- Marcar tareas como completadas o pendientes.
- Filtrar por estado, fecha o prioridad (si está implementado).
- Persistencia de datos mediante Entity Framework Core.
- API documentada con Swagger.

---

## 📁 Estructura del Proyecto
El proyecto está diseñado como solución de Visual Studio (`.sln`) e incluye:
- Backend en C# con ASP.NET Core.
- Entity Framework Core.
- Controladores API para gestionar tareas.

---

## ⚙️ Requisitos previos
1. **Instalar .NET SDK**
   - net8.0
   - Descarga desde 👉 https://dotnet.microsoft.com/en-us/download

2. **Instalar Git**
   - 👉 https://git-scm.com/downloads

3. (Opcional) **Docker y Docker Compose**
   - 👉 https://www.docker.com/get-started/

---

## 🚀 Ejecución en local
Abre PowerShell o terminal y ejecuta:
```powershell
# Clonar el repositorio
git clone https://github.com/Medgasan/PrivateTodoList.git
cd PrivateTodoList

# Restaurar dependencias
dotnet restore

# Ejecutar la aplicación
dotnet run --project ./PrivateTodoList/PrivateTodoList.csproj
```

Si está habilitado Swagger, podrás verlo en:

- https://localhost:5001/swagger

- http://localhost:5000/swagger

## 🐳 Ejecución con Docker (opcional)

Si el repositorio incluye un Dockerfile:
```powershell
docker build -t privatetodolist:local .
docker run --rm -p 5000:80 privatetodolist:local
```

## 🛠 Migraciones de base de datos

Si se usa Entity Framework Core:
```powershell
dotnet ef database update --project ./PrivateTodoList
```
Para crear una nueva migración:
```powershell
dotnet ef migrations add NombreMigracion --project ./PrivateTodoList
```
## 🧼 Limpieza

Para detener la ejecución:
```powershell
Ctrl + C
```
Si estás usando Docker:
```powershell
docker stop <id_contenedor>
```
## ❗ Solución de problemas

Problema: Error de versión de .NET.

Causa: SDK no compatible.

Solución: Instalar la versión indicada en .csproj.

Problema: Error de conexión a la base de datos.

Causa: Configuración incorrecta en appsettings.json.

Solución: Revisar credenciales y cadena de conexión.

## 📄 Licencia

MIT License — libre para usar, modificar y compartir.

💡 Créditos

Este proyecto fue desarrollado como ejemplo educativo de una API de lista de tareas en C# con ASP.NET Core y Entity Framework Core.
