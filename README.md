Resumen Técnico – Integración API Colombia
Objetivo

Se realizó la integración con el API público api-colombia.com, específicamente con los endpoints:

GET /api/v1/Region
GET /api/v1/Region/{id}
GET /api/v1/Department

El objetivo fue consumir esta información externa, almacenarla en una base de datos propia y exponer una nueva API interna con arquitectura empresarial.

Arquitectura Implementada

Se implementó una arquitectura en ASP.NET Core Web API con separación de responsabilidades:

Controllers → Exposición de endpoints internos

Services → Lógica de sincronización

Infrastructure → Cliente HTTP hacia API externa

Entities → Modelo de datos

DTOs → Modelos para deserialización del API externo

SQL Server → Persistencia local

Flujo de datos:

API Colombia (externa) -> Servicios de sincronización -> Base de datos SQL Server -> API interna (Enterprise.ColombiaCatalog)


Se creó la base de datos:

ColombiaCatalogDb
Tabla: Regions
Foreign Key para garantizar integridad referencial

Índice por RegionId para optimizar consultas

Endpoints Internos Implementados

Regions

POST /api/regions/sync

GET /api/regions

GET /api/regions/{id}

Departments

POST /api/departments/sync

GET /api/departments

GET /api/departments/by-region/{regionId}

Beneficios de la Solución

Independencia del API externo

Mejor rendimiento (consulta local)

Integridad referencial garantizada

Arquitectura escalable

Código estructurado bajo principios de separación de responsabilidades

Preparado para futuras extensiones (Cities, NaturalAreas, etc.)

Resultado

Se logró implementar exitosamente un catálogo relacional enterprise con:

Integración externa

Persistencia en SQL Server

API interna propia

Relaciones correctamente modeladas

Arquitectura limpia y mantenible
