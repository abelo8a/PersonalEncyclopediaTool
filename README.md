# DbEncyclopedia 📚

> ⚠️ **PROYECTO EN FASE EXPERIMENTAL**
> Este repositorio se encuentra actualmente en desarrollo activo, experimentación y auditoría de código (Sesión 2). Las arquitecturas, esquemas y clases están sujetos a cambios estructurales frecuentes. No se recomienda su uso en entornos de producción en su estado actual.

**DbEncyclopedia** es el componente central de backend y persistencia del ecosistema de datos `abelo8a`. Funciona como un motor de almacenamiento de alto rendimiento especializado en la ingesta, categorización y distribución ágil de conocimiento, contenidos estructurados y vocabulario.

Este módulo actúa como el núcleo de datos del ecosistema, integrándose de forma segura con herramientas periféricas como `World-Personal-Vocabulary-Tool`.

---

## 🚀 Arquitectura y Estado de Optimización

El sistema se encuentra bajo un proceso estricto de auditoría y refactorización, destacando los siguientes pilares técnicos:

### 🔒 Capa de Conexión y Seguridad
* **Pipeline SSH:** Validado y activo para asegurar el tránsito cifrado de datos con herramientas periféricas.
* **Guards de Escape:** Implementados a nivel de persistencia para mitigar vulnerabilidades y asegurar la integridad de las consultas.

### 🗄️ Capa de Base de Datos (Persistencia)
* **Procedimientos Almacenados:** 29 Stored Procedures completamente optimizados.
* **Alta Concurrencia:** Integración de directivas `NOLOCK` para habilitar lecturas sucias controladas, evitando bloqueos de tablas (*deadlocks*).
* **Consistencia Multilingüe:** Estandarización de tipos de datos Unicode homogéneos para prevenir errores de truncado y soportar caracteres globales.

### 💻 Capa de Aplicación (C#)
* **Gestión de Memoria:** Refactorización de entidades críticas (`Category.cs` y `Content.cs`) mediante bloques `using` para asegurar la liberación inmediata de recursos distribuidos.
* **Flexibilidad:** Implementación de propiedades dinámicas para un mapeo adaptativo de datos.

---

## 🛠️ Stack Tecnológico

* **Lenguaje principal:** C# (.NET Core / .NET Standard)
* **Motor de persistencia:** Microsoft SQL Server / T-SQL
* **Protocolo de comunicación:** SSH Tunneling

---

## 📋 Próximos Pasos (Auditoría en Curso)
* [x] Validación de Pipeline SSH.
* [x] Optimización de 29 Stored Procedures.
* [x] Refactor de `Category.cs` y `Content.cs`.
* [ ] Auditoría y refactorización de la siguiente clase del dominio de C#.
