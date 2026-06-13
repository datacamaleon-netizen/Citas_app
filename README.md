# CitasApp - Arquitectura Hexagonal

Proyecto de gestión de citas médicas refactorizado bajo el estilo arquitectónico de **Arquitectura Hexagonal (Ports and Adapters)**.

## ¿Por qué Arquitectura Hexagonal?
El sistema original mezclaba la lógica de negocio con la infraestructura web. Este refactor permite:
- **Independencia de la tecnología:** La lógica de negocio no sabe si está siendo llamada desde un navegador, una API móvil o un bot de WhatsApp.
- **Facilidad de pruebas:** Podemos probar los casos de uso sin depender de bases de datos externas o interfaces web.
- **Escalabilidad:** Se pueden añadir nuevos adaptadores (como una API para una App Móvil) sin modificar el núcleo de la aplicación.

## Estructura del Proyecto
- **CitasApp.Core:** Contiene el dominio (entidades) y los casos de uso (lógica de negocio). No tiene dependencias externas.
- **CitasApp.Infrastructure:** Contiene la implementación técnica (repositorios JSON, acceso a datos).
- **CitasApp.Web:** El adaptador de entrada que expone la aplicación al usuario.

## Estado del Proyecto
- **Arquitectura:** Hexagonal / Ports & Adapters.
- **Estado:** Funcional y compilado en .NET 8.0.
