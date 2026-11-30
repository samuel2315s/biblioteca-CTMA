# Sistema de Gestión de Biblioteca CTMA en C#

## Descripción

Proyecto de consola desarrollado en C# como parte del programa de Análisis y Desarrollo de Software (ADSO) del SENA.

El sistema permite gestionar libros, usuarios y préstamos mediante un menú interactivo, aplicando programación orientada a objetos (POO), colecciones, LINQ, interfaces, manejo de excepciones, arquitectura por capas y persistencia de datos con SQLite.

El proyecto evolucionó desde un sistema de menús con funcionalidades simuladas hasta una aplicación funcional que permite almacenar y consultar información de manera permanente.

## Objetivo

Desarrollar un sistema de gestión de biblioteca aplicando los conocimientos adquiridos durante la formación en C#, utilizando buenas prácticas de programación, almacenamiento de datos, separación de responsabilidades y control de versiones mediante Git Flow.

## Tecnologías utilizadas

- C#.
- .NET 10.
- SQLite.
- Microsoft.Data.Sqlite.
- ADO.NET.
- LINQ.
- Git.
- GitHub.
- Git Flow.
- Visual Studio Code.
- DB Browser for SQLite.

## Conceptos de programación aplicados

- Variables y tipos de datos.
- Estructuras condicionales.
- Ciclos iterativos.
- Funciones y métodos.
- Arreglos y listas.
- Programación orientada a objetos.
- Clases y objetos.
- Encapsulamiento.
- Constructores.
- Enumeraciones (enum).
- Interfaces.
- Inyección de dependencias mediante constructores.
- Expresiones lambda.
- Consultas LINQ.
- Manejo de excepciones con try-catch.
- Excepciones personalizadas.
- Patrón repositorio.
- Arquitectura por capas.
- Operaciones CRUD.
- Consultas SQL parametrizadas.
- Transacciones de base de datos.
- Persistencia de datos.

## Evolución del proyecto

| Etapa | Descripción |
|---|---|
| Sintaxis básica | Implementación de menús, funciones y estructuras de control. |
| Programación orientada a objetos | Creación de las clases Libro, Usuario y Prestamo. |
| Colecciones | Almacenamiento temporal mediante List y comparación con arreglos. |
| LINQ | Implementación de búsquedas, filtros, ordenamientos y estadísticas. |
| Excepciones | Validaciones y manejo controlado de errores. |
| Persistencia de datos - EV10 | Implementación de SQLite, repositorios, interfaces y transacciones. |

## Funcionalidades

### Gestión de libros

- Registrar libros.
- Generar identificadores automáticamente.
- Registrar ISBN único.
- Consultar todos los libros.
- Buscar libros por título.
- Buscar libros por autor.
- Buscar libros por ISBN.
- Ordenar libros alfabéticamente por título.
- Ordenar libros por año de publicación.
- Actualizar la información de los libros.
- Eliminar libros que no tengan préstamos asociados.
- Consultar la disponibilidad de los libros.

### Gestión de usuarios

- Registrar usuarios.
- Generar identificadores automáticamente.
- Registrar documentos de identidad únicos.
- Registrar información de contacto.
- Consultar todos los usuarios.
- Buscar usuarios por nombre.
- Buscar usuarios por documento.
- Ordenar usuarios alfabéticamente.
- Actualizar información de usuarios.
- Activar y desactivar usuarios.
- Eliminar definitivamente usuarios sin préstamos asociados.

### Gestión de préstamos

- Registrar préstamos.
- Asociar un libro con un usuario.
- Validar la disponibilidad del libro.
- Validar que el usuario se encuentre activo.
- Establecer un plazo inicial de devolución de 14 días.
- Consultar todos los préstamos.
- Buscar préstamos por ID.
- Buscar préstamos por estado.
- Ordenar préstamos por fecha límite.
- Actualizar el plazo de devolución.
- Registrar devoluciones.
- Actualizar automáticamente la disponibilidad del libro.
- Identificar préstamos vencidos.
- Eliminar préstamos devueltos.

### Estados de los préstamos

Los préstamos se clasifican mediante la enumeración `EstadoPrestamo`.

| Estado | Descripción |
|---|---|
| Activo | El préstamo se encuentra vigente. |
| Devuelto | El usuario realizó la devolución del libro. |
| Vencido | El préstamo superó la fecha límite sin ser devuelto. |

### Estadísticas e indicadores (KPIs)

El sistema permite consultar los siguientes indicadores:

- Total de libros registrados.
- Total de libros disponibles.
- Total de libros prestados.
- Total de usuarios registrados.
- Total de usuarios activos.
- Total de usuarios inactivos.
- Total de préstamos registrados.
- Total de préstamos activos.
- Total de préstamos vencidos.
- Total de préstamos devueltos.
- Promedio de días de préstamo.

Los indicadores se calculan mediante LINQ y consultas SQL utilizando `ExecuteScalar()`.

### Comparación entre Array y List

El sistema incluye una funcionalidad que permite comparar el uso de arreglos y listas en C#.

Esta opción permite comprender las diferencias entre una estructura de tamaño fijo y una colección dinámica.

## Estructura del menú

```text
Menú principal
├── 1. Gestionar libros
│   ├── 1. Mostrar todos
│   ├── 2. Buscar por título
│   ├── 3. Buscar por autor
│   ├── 4. Ordenar por título
│   ├── 5. Ordenar por año
│   ├── 6. Eliminar libro
│   ├── 7. Agregar libro
│   ├── 8. Buscar por ISBN
│   ├── 9. Actualizar libro
│   └── 0. Regresar
│
├── 2. Gestionar usuarios
│   ├── 1. Mostrar todos
│   ├── 2. Buscar por nombre
│   ├── 3. Ordenar por nombre
│   ├── 4. Desactivar usuario
│   ├── 5. Agregar usuario
│   ├── 6. Buscar por documento
│   ├── 7. Actualizar usuario
│   ├── 8. Eliminar usuario definitivamente
│   └── 0. Regresar
│
├── 3. Gestionar préstamos
│   ├── 1. Mostrar todos
│   ├── 2. Buscar por ID
│   ├── 3. Buscar por estado
│   ├── 4. Ordenar por fecha límite
│   ├── 5. Registrar devolución
│   ├── 6. Eliminar préstamo devuelto
│   ├── 7. Agregar préstamo
│   ├── 8. Actualizar plazo del préstamo
│   └── 0. Regresar
│
├── 4. Ver estadísticas
├── 5. Comparación Array vs List
└── 0. Salir
```

## Estructura del proyecto

```text
biblioteca-CTMA/
│
├── .gitignore
├── README.md
│
└── biblioteca-sena/
    │
    ├── Data/
    │   └── Database.cs
    │
    ├── models/
    │   ├── libro.cs
    │   ├── usuario.cs
    │   ├── Prestamo.cs
    │   └── EstadoPrestamo.cs
    │
    ├── Repositories/
    │   ├── ILibroRepository.cs
    │   ├── LibroRepository.cs
    │   ├── IUsuarioRepository.cs
    │   ├── UsuarioRepository.cs
    │   ├── IPrestamoRepository.cs
    │   └── PrestamoRepository.cs
    │
    ├── services/
    │   ├── LibroService.cs
    │   ├── UsuarioService.cs
    │   └── PrestamoService.cs
    │
    ├── Exceptions/
    │   └── LibroNoDisponibleException.cs
    │
    ├── Program.cs
    └── biblioteca-sena.csproj
```

## Arquitectura del sistema

El proyecto utiliza una arquitectura por capas que permite separar las responsabilidades de cada componente, facilitando el mantenimiento y la organización del código.

```text
Program.cs
    │
    ▼
Services
    │
    ▼
Interfaces de repositorios
    │
    ▼
Repositories
    │
    ▼
Data / Database.cs
    │
    ▼
SQLite / biblioteca.db
```

| Capa | Responsabilidad |
|---|---|
| Models | Representar las entidades del sistema. |
| Services | Implementar las reglas de negocio, validaciones, búsquedas y estadísticas. |
| Repositories | Ejecutar las operaciones de acceso a datos mediante SQL. |
| Data | Configurar la conexión e inicializar la base de datos. |
| Exceptions | Gestionar excepciones personalizadas. |
| Program.cs | Gestionar los menús y la interacción con el usuario. |

## Modelos del sistema

### Libro

Representa los libros registrados en la biblioteca.

| Propiedad | Descripción |
|---|---|
| Id | Identificador único del libro. |
| Isbn | Código de identificación del libro. |
| Titulo | Título del libro. |
| Autor | Autor del libro. |
| AnioPublicacion | Año de publicación. |
| Disponible | Indica si el libro está disponible. |

### Usuario

Representa las personas registradas en la biblioteca.

| Propiedad | Descripción |
|---|---|
| Id | Identificador único del usuario. |
| Documento | Documento de identidad. |
| Nombre | Nombre del usuario. |
| Contacto | Información de contacto. |
| Activo | Indica si el usuario está activo. |

### Prestamo

Representa la relación entre un usuario y un libro prestado.

| Propiedad | Descripción |
|---|---|
| Id | Identificador único del préstamo. |
| Libro | Libro asociado al préstamo. |
| Usuario | Usuario asociado al préstamo. |
| FechaPrestamo | Fecha de registro del préstamo. |
| FechaVencimiento | Fecha límite de devolución. |
| FechaDevolucion | Fecha en la que se devuelve el libro. |
| Estado | Estado actual del préstamo. |

## Persistencia de datos con SQLite

A partir de la evidencia EV10, el sistema reemplaza el almacenamiento temporal mediante listas por una base de datos SQLite.

Se utiliza el proveedor `Microsoft.Data.Sqlite` para establecer la conexión y ejecutar las operaciones SQL desde C#.

La base de datos se crea automáticamente al iniciar la aplicación mediante el método `Initialize()` de la clase `Database`.

### Características de la base de datos

- Almacenamiento permanente de información.
- Creación automática de tablas.
- Identificadores generados automáticamente.
- Claves primarias.
- Claves foráneas.
- Restricciones UNIQUE.
- Restricciones NOT NULL.
- Restricciones CHECK.
- Tablas STRICT.
- Consultas parametrizadas.
- Integridad referencial.
- Transacciones.

### Tablas de la base de datos

#### Tabla libros

| Columna | Tipo |
|---|---|
| id | INTEGER - PRIMARY KEY |
| isbn | TEXT - UNIQUE |
| titulo | TEXT |
| autor | TEXT |
| anio | INTEGER |
| disponible | INTEGER |

#### Tabla usuarios

| Columna | Tipo |
|---|---|
| id | INTEGER - PRIMARY KEY |
| documento | TEXT - UNIQUE |
| nombre | TEXT |
| contacto | TEXT |
| activo | INTEGER |

#### Tabla prestamos

| Columna | Tipo |
|---|---|
| id | INTEGER - PRIMARY KEY |
| libro_id | INTEGER - FOREIGN KEY |
| usuario_id | INTEGER - FOREIGN KEY |
| fecha_prestamo | TEXT |
| fecha_limite | TEXT |
| fecha_devolucion | TEXT |
| estado | TEXT |

### Relaciones de la base de datos

```text
LIBROS (1) ───────── (N) PRESTAMOS

USUARIOS (1) ─────── (N) PRESTAMOS
```

Un libro puede tener varios préstamos registrados a lo largo del tiempo, pero no debe tener más de un préstamo abierto simultáneamente.

Un usuario puede tener varios préstamos asociados.

Las fechas se almacenan en formato ISO 8601, los valores booleanos como 0 y