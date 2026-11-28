# Sistema de Biblioteca - Proyecto de Consola en C# (EV10)

Sistema de Biblioteca en consola desarrollado con C# sobre .NET 10. Aplica POO, capa de servicios, **persistencia en
SQLite mediante ADO.NET (`Microsoft.Data.Sqlite`) con patrón repositorio**, transacciones y manejo de excepciones de
acceso a datos, integrando todo con Git Flow.

## EV10 - Persistencia de datos con SQLite y patrón repositorio

El almacenamiento en `List<T>` fue reemplazado por una base de datos SQLite, de modo que los libros, usuarios y
préstamos se conservan entre ejecuciones de la aplicación.

### Estructura del proyecto

```
Biblioteca/
├── Data/
│   └── Database.cs              Conexión (SqliteConnectionStringBuilder) e Initialize() con el esquema
├── Models/                      Entidades del dominio
│   ├── Libro.cs                 Id, Isbn, Titulo, Autor, Anio, Categoria, Disponible
│   ├── Usuario.cs               Id, Documento, Nombre, Email, Telefono, Activo
│   ├── Prestamo.cs              Id, LibroId, UsuarioId, fechas, Estado + navegación
│   └── EstadoPrestamo.cs
├── Repositories/                Acceso a datos (interfaces + implementaciones SQLite)
│   ├── ILibroRepository.cs / LibroRepository.cs
│   ├── IUsuarioRepository.cs / UsuarioRepository.cs
│   └── IPrestamoRepository.cs / PrestamoRepository.cs
├── Services/                    Reglas de negocio y KPIs sobre los repositorios
│   ├── LibroService.cs
│   ├── UsuarioService.cs
│   └── PrestamoService.cs
├── Exceptions/
│   └── ExcepcionesBiblioteca.cs DatoDuplicadoException, ReglaNegocioException, LibroNoDisponibleException
└── Program.cs                   Menú de consola
```

Responsabilidad de cada capa:

- **Data**: cadena de conexión (`DataSource`, `Mode = ReadWriteCreate`, `ForeignKeys = true`) e inicialización del esquema.
- **Models**: entidades del dominio, sin conocimiento de la base de datos.
- **Repositories**: SQL parametrizado, mapeo de filas a objetos y transacciones.
- **Services**: validaciones de negocio, búsquedas, ordenaciones y KPIs.

### Esquema de la base de datos

`Database.Initialize()` crea las tablas con `CREATE TABLE IF NOT EXISTS`, `PRIMARY KEY`, `NOT NULL`, restricciones
`CHECK`, claves foráneas y el modificador `STRICT`:

```sql
CREATE TABLE IF NOT EXISTS libros (
    id INTEGER PRIMARY KEY,
    isbn TEXT NOT NULL UNIQUE,
    titulo TEXT NOT NULL CHECK(length(trim(titulo)) > 0),
    autor TEXT NOT NULL CHECK(length(trim(autor)) > 0),
    anio INTEGER NOT NULL CHECK(anio > 0),
    categoria TEXT NOT NULL DEFAULT '',
    disponible INTEGER NOT NULL DEFAULT 1 CHECK(disponible IN (0, 1))
) STRICT;

CREATE TABLE IF NOT EXISTS usuarios (
    id INTEGER PRIMARY KEY,
    documento TEXT NOT NULL UNIQUE CHECK(length(trim(documento)) > 0),
    nombre TEXT NOT NULL CHECK(length(trim(nombre)) > 0),
    email TEXT NOT NULL DEFAULT '',
    telefono TEXT NOT NULL DEFAULT '',
    activo INTEGER NOT NULL DEFAULT 1 CHECK(activo IN (0, 1))
) STRICT;

CREATE TABLE IF NOT EXISTS prestamos (
    id INTEGER PRIMARY KEY,
    libro_id INTEGER NOT NULL,
    usuario_id INTEGER NOT NULL,
    fecha_prestamo TEXT NOT NULL,
    fecha_limite TEXT NOT NULL,
    fecha_devolucion TEXT,
    estado TEXT NOT NULL DEFAULT 'Activo' CHECK(estado IN ('Activo', 'Devuelto', 'Vencido')),
    FOREIGN KEY (libro_id) REFERENCES libros(id),
    FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
) STRICT;
```

Convenciones: booleanos como `INTEGER` (0/1), fechas como `TEXT` en ISO 8601 (`yyyy-MM-ddTHH:mm:ss`) y el enum
`EstadoPrestamo` como `TEXT`. Además del esquema mínimo de la actividad se conservan `categoria`, `email` y `telefono`,
propiedades que el modelo ya tenía en las actividades anteriores.

La base se guarda en `%LOCALAPPDATA%\Biblioteca_Sena\biblioteca.db` (Windows), es decir, en el directorio local de
datos del usuario. La ruta se muestra al iniciar la aplicación y en el menú de persistencia.

### Patrón repositorio

Cada entidad tiene un contrato propio y una implementación SQLite que recibe la instancia de `Database` por el
constructor:

```csharp
public interface ILibroRepository
{
    long Crear(Libro libro);
    IReadOnlyList<Libro> ObtenerTodos();
    Libro? ObtenerPorId(long id);
    bool Actualizar(Libro libro);
    bool Eliminar(long id);
    int Contar();
    int ContarDisponibles();
}
```

Detalles de implementación:

- Solo consultas **parametrizadas** (`Parameters.AddWithValue`); ningún valor se concatena al SQL.
- `ExecuteNonQuery()` para INSERT, UPDATE y DELETE, `ExecuteReader()` para consultas y `ExecuteScalar()` para conteos y
  para recuperar el identificador generado con `RETURNING id`.
- Conexiones, comandos y lectores liberados con `using`.
- Mapeo de filas a objetos en métodos privados (`MapearLibro`, `MapearUsuario`, `MapearPrestamo`).
- Los préstamos se leen con `INNER JOIN` a `libros` y `usuarios`, así que el detalle muestra el título, el autor y el
  nombre reales.
- Al menos dos KPIs se resuelven con `ExecuteScalar()`: total de libros (`Contar`) y préstamos activos
  (`ContarActivos`), además de libros disponibles y usuarios activos.

### Transacciones

Registrar un préstamo inserta en `prestamos` y marca el libro como no disponible en una sola transacción; la devolución
actualiza el préstamo y libera el libro de la misma forma. Si algo falla se hace `Rollback()` y no queda ningún cambio a
medias:

```csharp
using var connection = database.GetConnection();
using var transaction = connection.BeginTransaction();
try
{
    // 1. INSERT INTO prestamos ... RETURNING id   (command.Transaction = transaction)
    // 2. UPDATE libros SET disponible = 0 WHERE id = @libroId
    transaction.Commit();
}
catch
{
    transaction.Rollback();
    throw;
}
```

Eliminar un préstamo activo también libera el libro dentro de la misma transacción (`PrestamoRepository.Eliminar`).

### Manejo de excepciones

- `SqliteException` con filtro por código (`when (ex.SqliteErrorCode == 19)`) se convierte en
  `DatoDuplicadoException` con un mensaje entendible para ISBN o documento duplicado.
- Los servicios validan los datos antes de llegar a la base y lanzan `ReglaNegocioException` o
  `LibroNoDisponibleException` (libro prestado, usuario inactivo, datos vacíos, días inválidos).
- El menú captura `BibliotecaException` y muestra el mensaje, y `Main` captura `SqliteException` para que un fallo de
  acceso a datos no cierre la aplicación sin explicación.

### Cómo ejecutar

```bash
dotnet build
dotnet run --project Biblioteca
```

Menú principal:

```
1. Libros                (registrar, listar, detalle, actualizar, eliminar)
2. Usuarios              (registrar, listar, detalle, actualizar, eliminar)
3. Préstamos             (crear, listar, detalle, devolución, eliminar)
4. Búsquedas y reportes  (búsquedas, vencidos, KPIs)
5. Persistencia SQLite   (verificar datos guardados, recargar, reiniciar datos)
6. Probar Objetos y Modelos
7. Comparación Array vs List
8. Salir
```

En el primer arranque, si la base está vacía, se cargan datos de ejemplo (2 libros, 2 usuarios y 1 préstamo).

### Cómo comprobar la persistencia

1. `1 → 1` registra un libro nuevo (ISBN, título, autor, año, categoría).
2. `8 → N` sale y `dotnet run --project Biblioteca` vuelve a iniciar.
3. `1 → 2` lista los libros: el nuevo sigue ahí porque se leyó desde SQLite.
4. `5 → 1` muestra la ruta del archivo `.db` y el conteo de registros por tabla.
5. `3 → 1` crea un préstamo indicando el ID del libro y el documento del usuario; el libro pasa a `Disponible: False`.
6. Reinicia, `3 → 4` registra la devolución; el libro vuelve a `Disponible: True`.
7. Para inspeccionar las tablas: abre el `.db` con DB Browser for SQLite o ejecuta
   `sqlite3 "%LOCALAPPDATA%\Biblioteca_Sena\biblioteca.db" "select * from prestamos;"`.

La evidencia completa de la verificación está en [docs/EV10-evidencias.md](docs/EV10-evidencias.md).

### Git Flow

Ramas de la actividad, todas creadas desde `develop` y fusionadas con `git merge --no-ff`:

| Rama | Contenido |
| --- | --- |
| `feature/sqlite-setup` | Paquete `Microsoft.Data.Sqlite` 10.0.* y clase `Database` con la conexión |
| `feature/database-schema` | `Initialize()` con el esquema `STRICT`, restricciones y claves foráneas |
| `feature/libro-repository` | Modelo `Libro`, `ILibroRepository`, `LibroRepository` y `LibroService` |
| `feature/usuario-repository` | Modelo `Usuario`, `IUsuarioRepository`, `UsuarioRepository` y `UsuarioService` |
| `feature/prestamo-repository` | Modelo `Prestamo`, `IPrestamoRepository`, `PrestamoRepository` y `PrestamoService` |
| `feature/services-refactor` | Servicios y menú sobre repositorios, KPIs, excepciones y menú de persistencia |
| `feature/prestamo-transactions` | Transacciones en préstamos, devoluciones y eliminación |
| `feature/persistence-evidence` | Documentación y evidencia de persistencia |
| `release/1.1.0` | Integración final en `master` (main) y `develop`, etiquetada `v1.1.0` |

Flujo aplicado:

```bash
git checkout develop
git checkout -b feature/<nombre>
# ... commits ...
git checkout develop
git merge --no-ff feature/<nombre>

git checkout -b release/1.1.0 develop
git checkout master
git merge --no-ff release/1.1.0
git checkout develop
git merge --no-ff release/1.1.0
git tag -a v1.1.0 -m "EV10 - Persistencia con SQLite"
```

`.gitignore` excluye `bin/`, `obj/` y los archivos `*.db` (base de datos generada en tiempo de ejecución).
