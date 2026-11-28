# Sistema de Biblioteca - Proyecto de Consola en C# (EV10)

Proyecto de consola desarrollado en C# (.NET) para el Sistema de Biblioteca, aplicando POO, colecciones, capa de
servicios, **persistencia en base de datos SQLite con el patrón Repository** y Git Flow.

## EV10 - Persistencia con SQLite y patrón Repository

La EV10 incorpora almacenamiento persistente: los datos dejan de vivir en memoria y se guardan en una base de datos
SQLite, de modo que la información sigue existiendo cuando se cierra y se vuelve a abrir la aplicación.

### Arquitectura por capas

```
Biblioteca/
├── Models/            Libro, Usuario, Prestamo, EstadoPrestamo (entidades del dominio)
├── Repositories/      Acceso a datos: interfaces + implementaciones sobre SQLite
│   ├── DbConnectionFactory.cs      Conexión única configurada (ruta + claves foráneas)
│   ├── DatabaseInitializer.cs      Creación del esquema (DDL)
│   ├── ILibroRepository.cs         Contrato del repositorio de libros
│   ├── LibroRepository.cs          CRUD + consultas con parámetros
│   ├── IUsuarioRepository.cs
│   ├── UsuarioRepository.cs
│   ├── IPrestamoRepository.cs
│   └── PrestamoRepository.cs       CRUD + consultas con JOIN a libros y usuarios
├── Services/          Reglas de negocio sobre los repositorios (Libro, Usuario, Prestamo)
└── Program.cs         Menú de consola (interfaz de usuario)
```

Los servicios dependen de **interfaces** (`ILibroRepository`, `IUsuarioRepository`, `IPrestamoRepository`), no de las
clases concretas, por lo que la persistencia se puede cambiar sin tocar el menú ni las reglas de negocio.

### Esquema de la base de datos

```sql
CREATE TABLE Libros (
    Id TEXT PRIMARY KEY,
    Titulo TEXT NOT NULL,
    Autor TEXT NOT NULL,
    Anio INTEGER NOT NULL,
    Categoria TEXT NOT NULL,
    Disponible INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE Usuarios (
    Documento TEXT PRIMARY KEY,
    Nombre TEXT NOT NULL,
    Email TEXT NOT NULL,
    Telefono TEXT NOT NULL,
    Activo INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE Prestamos (
    Id TEXT PRIMARY KEY,
    LibroId TEXT NOT NULL,
    UsuarioDocumento TEXT NOT NULL,
    FechaPrestamo TEXT NOT NULL,
    FechaDevolucion TEXT,
    Estado TEXT NOT NULL DEFAULT 'Activo',
    FOREIGN KEY (LibroId) REFERENCES Libros(Id),
    FOREIGN KEY (UsuarioDocumento) REFERENCES Usuarios(Documento)
);
```

Detalles de implementación relevantes:

- Todas las consultas usan **parámetros** (`@id`, `@titulo`, ...) para evitar inyección SQL.
- La conexión activa **claves foráneas** (`PRAGMA foreign_keys`), de modo que no se puede crear un préstamo de un
  libro o usuario inexistente, ni borrar un libro que tenga préstamos.
- Al registrar un préstamo el libro pasa a `Disponible = 0`; al registrar la devolución (o eliminar un préstamo
  activo) vuelve a `Disponible = 1`. La regla vive en `PrestamoService`.
- La ruta de la base de datos es estable (no depende de la carpeta desde donde se ejecute):
  `%LOCALAPPDATA%\Biblioteca_Sena\biblioteca.db` en Windows. Se puede sobreescribir con la variable de entorno
  `BIBLIOTECA_DB_PATH` (útil para pruebas con una base limpia).

### Requisitos

- SDK de .NET 10 (`dotnet --version`).
- El paquete `Microsoft.Data.Sqlite` ya está referenciado en `Biblioteca.csproj` y se restaura con `dotnet build`.

### Cómo ejecutar

```bash
dotnet run --project Biblioteca
```

Menú principal:

```
1. Libros          (CRUD persistente)
2. Usuarios        (CRUD persistente)
3. Préstamos       (crear, listar, detalle, devolución, eliminar)
4. Búsquedas y reportes (búsquedas, vencidos, KPIs calculados desde SQLite)
5. Persistencia SQLite  (verificar datos guardados, recargar, reiniciar datos)
6. Probar Objetos y Modelos
7. Comparación Array vs List
8. Salir
```

### Cómo comprobar que la persistencia funciona

1. Ejecuta la aplicación y registra un libro nuevo (`1 → 1`, por ejemplo `L010`, `Patrones de diseño`, `Erich Gamma`,
   `1994`, `Ingeniería`).
2. Sal de la aplicación (`8 → S` para guardar y salir, o `8 → N`).
3. Vuelve a ejecutarla. Entra a `1 → 2` (listar libros): el libro `L010` sigue ahí, porque se leyó desde SQLite.
4. Con `5 → 1` la aplicación muestra la ruta del archivo `.db` y cuántos registros hay en cada tabla.
5. Préstamos: crea `P100` con el libro `L010` y el documento `10203040` (`3 → 1`). El libro queda `Disponible: False`.
   Intenta prestar el mismo libro a otro usuario: la aplicación lo rechaza porque ya está prestado.
6. Reinicia la aplicación, entra a `3 → 2` (préstamos activos) y registra la devolución (`3 → 4`, ID `P100`). El
   libro vuelve a estar disponible y ambos cambios quedan guardados.
7. `5 → 3` reinicia los datos de las tres tablas y vuelve a cargar los datos iniciales.

La evidencia de una ejecución de verificación sobre la capa de persistencia está en
[docs/EV10-evidencias.md](docs/EV10-evidencias.md).

### Git Flow aplicado

- `master`: rama estable de entrega (recibe merges desde `develop`).
- `develop`: rama de integración.
- `feature/*`: una rama por módulo o incremento, con commits descriptivos y merge vía `--no-ff` a `develop`.

Ramas usadas en la EV10:

| Rama | Propósito |
| --- | --- |
| `feature/persistence-repository` | Conexión SQLite, esquema, repositorios, servicios desacoplados y menú de persistencia |
| `feature/persistence-repository` (fixes) | Ruta estable de la base, claves foráneas, préstamos con datos reales y consistencia de disponibilidad |

Secuencia:

```bash
git checkout develop
git checkout -b feature/persistence-repository
# ... commits ...
git checkout develop
git merge --no-ff feature/persistence-repository
git checkout master
git merge --no-ff develop
git push origin develop master feature/persistence-repository
```
