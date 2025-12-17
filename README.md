# Refactorización de Sistema Vehicular - Mejores Prácticas

Este proyecto es una solución técnica para el taller de Ingeniería Web, enfocada en resolver deuda técnica y aplicar arquitectura de software robusta.

## Tecnologías
* .NET Core / ASP.NET Core MVC
* C#

## Patrones de Diseño Implementados
1.  **Repository Pattern & DIP:** Desacoplamiento de la capa de datos para permitir pruebas sin BD.
2.  **Builder Pattern:** Gestión escalable de la creación de vehículos con múltiples propiedades por defecto.
3.  **Factory Method:** Extensibilidad para nuevos modelos (Ford Mustang, Explorer, Escape) cumpliendo OCP.

## Instalación y Ejecución
1.  Clonar el repositorio.
2.  Abrir la solución en Visual Studio.
3.  Ejecutar el proyecto (IIS Express o Kestrel).
