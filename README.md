# Proyecto Básico en C# - Gestor de Tareas

Este es un proyecto **básico pero completo en C#** que implementa un gestor de tareas en consola.  
Permite **agregar, listar, completar y guardar tareas** en un archivo de texto.

## 🚀 Requisitos
- Visual Studio 2022 o superior **o** Visual Studio Code con SDK de .NET 6 instalado.
- Windows, Linux o Mac (compatible con .NET 6).

## 📂 Estructura del proyecto
```
ProyectoBasicoCSharp/
│── ProyectoBasico.sln
│── ProyectoBasico/
│   ├── ProyectoBasico.csproj
│   ├── Program.cs
│   ├── Models/
│   │   └── Tarea.cs
│   ├── Services/
│   │   └── TareaService.cs
│   └── Data/
│       └── tareas.txt
```

## ▶️ Ejecución con Visual Studio
1. Abre el archivo `ProyectoBasico.sln` con Visual Studio.
2. Presiona **F5** o el botón "Ejecutar".
3. Usa el menú en consola para gestionar tus tareas.

## ▶️ Ejecución con .NET CLI (VS Code o terminal)
1. Abre una terminal en la carpeta del proyecto:
   ```bash
   cd ProyectoBasico
   ```
2. Ejecuta:
   ```bash
   dotnet run
   ```

## 📋 Funcionalidades
- **Agregar tarea**: escribir descripción y se guarda automáticamente.
- **Listar tareas**: muestra todas las tareas (pendientes o completadas).
- **Completar tarea**: marcar una tarea existente como completada.
- **Persistencia**: las tareas se guardan en `Data/tareas.txt`.

## 📝 Ejemplo de uso en consola
```
====== GESTOR DE TAREAS ======
1. Listar tareas
2. Agregar tarea
3. Completar tarea
0. Salir
Selecciona una opción:
```

## 👨‍💻 Autor
Proyecto generado automáticamente como ejemplo educativo de C#.
