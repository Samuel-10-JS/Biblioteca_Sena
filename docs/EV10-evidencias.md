# EV10 - Evidencia de persistencia con SQLite

Verificación ejecutada sobre la capa de persistencia del proyecto: `Database.Initialize()`, los tres repositorios y los
servicios con sus transacciones. Cada comprobación abre y cierra su propia conexión a SQLite, y el segundo bloque se
ejecuta en **un proceso distinto** al primero para demostrar que los datos sobreviven al reinicio de la aplicación.

Base de datos usada en la prueba (separada de la del estudiante, inyectando la ruta por el constructor de `Database`):

```
DB_PATH=<carpeta-de-prueba>/biblioteca.db
```

## Proceso 1 - registro de datos y validaciones

```
DB_PATH=<carpeta-de-prueba>/biblioteca.db (modo write)
OK    INSERT devuelve el id autogenerado (id=1)
OK    préstamo registrado con id generado (id=1)
OK    el libro queda no disponible al prestarlo
OK    rechaza ISBN duplicado -> Ya existe un libro registrado con el ISBN '978-84-415-4285-4'.
OK    rechaza usuario inactivo -> El usuario 'Carlos Ruiz' está inactivo y no puede recibir préstamos.
OK    rechaza libro no disponible -> El libro 'C# Avanzado' no está disponible: tiene un préstamo activo.
OK    valida datos en el servicio -> El ISBN del libro es obligatorio.
OK    la transacción hace rollback: el libro sigue disponible
RESULTADO: todas las verificaciones pasaron
```

## Proceso 2 - lectura desde la base ya creada

```
DB_PATH=<carpeta-de-prueba>/biblioteca.db (modo check)
OK    el préstamo sobrevive al reinicio del proceso
OK    recupera el libro real con JOIN (Titulo='C# Avanzado')
OK    recupera el usuario real con JOIN (Nombre='Ana Pérez')
OK    la disponibilidad del libro persiste
OK    la devolución cambia el estado a Devuelto
OK    el libro vuelve a estar disponible
OK    el estado Devuelto persiste tras releer
OK    la disponibilidad persiste tras releer
OK    las claves foráneas impiden borrar un libro con préstamos
KPIs (ExecuteScalar): libros=2 usuarios=2 prestamos=1 activos=0 vencidos=0
RESULTADO: todas las verificaciones pasaron
```

## Qué demuestra cada punto

| Verificación | Criterio evaluado |
| --- | --- |
| `INSERT ... RETURNING id` devuelve el id | Identificadores autogenerados y `ExecuteScalar()` |
| El préstamo existe en el segundo proceso | Persistencia efectiva entre ejecuciones |
| El préstamo muestra título y usuario reales | Relaciones resueltas con `JOIN` entre las tres tablas |
| La disponibilidad del libro se conserva | Estado del dominio persistido |
| El estado `Devuelto` persiste | `UPDATE` persistente en devoluciones |
| Falla la inserción y el libro sigue disponible | Transacción con `Rollback()` en préstamos |
| No se puede borrar un libro con préstamos | Integridad referencial (`ForeignKeys = true`) |
| Se rechazan ISBN duplicado, usuario inactivo y libro prestado | Excepciones de negocio y `SqliteException` código 19 |
| Conteos y KPIs | `ExecuteScalar()` para totales y activos |

## Prueba manual en la consola

```bash
dotnet run --project Biblioteca
```

1. `1 → 1` registra un libro (por ejemplo ISBN `978-84-376-0494-7`, `Patrones de diseño`, `Erich Gamma`, `1994`,
   `Ingeniería`).
2. `8 → N` para salir y vuelve a ejecutar la aplicación.
3. `1 → 2` lista los libros: el registrado sigue presente porque se cargó desde SQLite.
4. `5 → 1` muestra la ruta del archivo `.db` y la cantidad de libros, usuarios y préstamos guardados.
5. `3 → 1` crea un préstamo con el ID del libro y el documento `10203040`; el libro queda `Disponible: False`.
6. Reinicia, `3 → 4` registra la devolución; el libro vuelve a estar disponible.
7. `4 → 4` muestra los KPIs calculados con `ExecuteScalar()` sobre la base de datos.

## Inspección del archivo de la base de datos

Con `sqlite3`:

```bash
sqlite3 "%LOCALAPPDATA%\Biblioteca_Sena\biblioteca.db" ".tables"
sqlite3 "%LOCALAPPDATA%\Biblioteca_Sena\biblioteca.db" "select id, isbn, titulo, disponible from libros;"
sqlite3 "%LOCALAPPDATA%\Biblioteca_Sena\biblioteca.db" "select id, libro_id, usuario_id, estado from prestamos;"
```

O abriendo el mismo archivo con **DB Browser for SQLite** y revisando las pestañas *Database Structure* y *Browse Data*.
