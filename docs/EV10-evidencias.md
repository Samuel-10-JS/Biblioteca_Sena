# EV10 - Evidencia de persistencia con SQLite

Verificación ejecutada sobre la capa de persistencia del proyecto (misma lógica que usan los menús de la aplicación:
`DatabaseInitializer`, repositorios y servicios). Cada paso abre una conexión nueva a SQLite, y el segundo bloque se
ejecuta en **un proceso distinto** al primero para comprobar que los datos sobreviven al cierre de la aplicación.

Base de datos usada durante la prueba (aislada de la del estudiante mediante `BIBLIOTECA_DB_PATH`):

```
BIBLIOTECA_DB_PATH=<carpeta-de-prueba>/biblioteca.db
```

## Proceso 1 - registro de datos

```
DB_PATH=<carpeta-de-prueba>/biblioteca.db (modo write)
OK   registrar préstamo P001 -> Préstamo 'P001' registrado en SQLite.
OK   el libro L001 queda marcado como no disponible
OK   rechaza ID duplicado -> Ya existe un préstamo registrado con el ID 'P001'.
OK   rechaza libro inexistente -> El libro 'ZZZ' no existe en la base de datos.
OK   rechaza usuario inexistente -> El usuario '000' no existe en la base de datos.
RESULTADO: todas las verificaciones pasaron
```

## Proceso 2 - lectura desde la base de datos ya creada

```
DB_PATH=<carpeta-de-prueba>/biblioteca.db (modo check)
OK   el préstamo P001 sobrevive al reinicio del proceso
OK   el préstamo trae el libro real desde SQLite (Titulo='C# Avanzado')
OK   el préstamo trae el usuario real desde SQLite (Nombre='Ana Pérez')
OK   la disponibilidad del libro persistió como no disponible
OK   registrar devolución -> Devolución del préstamo 'P001' registrada en SQLite.
OK   el estado Devuelto persiste en SQLite
OK   el libro vuelve a estar disponible tras la devolución
OK   no permite borrar un libro con préstamos asociados (FK activas)
KPIs: libros=2 usuarios=2 prestamos=1 activos=0 devueltos=1 vencidos=0
RESULTADO: todas las verificaciones pasaron
```

## Qué demuestra cada punto

| Verificación | Concepto evaluado |
| --- | --- |
| El préstamo P001 existe en el segundo proceso | Persistencia real en disco, no en memoria |
| El préstamo muestra el título y el usuario reales | Relaciones recuperadas con `JOIN` entre las tres tablas |
| La disponibilidad del libro se conserva | El estado del dominio se persiste junto con los datos |
| El estado `Devuelto` se conserva | Actualizaciones (`UPDATE`) persistentes |
| No se puede borrar un libro con préstamos | Integridad referencial (`PRAGMA foreign_keys = ON`) |
| Se rechazan IDs duplicados, libros y usuarios inexistentes | Validaciones de negocio en `PrestamoService` |

## Prueba manual en la aplicación

```bash
dotnet run --project Biblioteca
```

1. `1 -> 1` registrar un libro (por ejemplo `L010`, `Patrones de diseño`, `Erich Gamma`, `1994`, `Ingeniería`).
2. `8 -> N` salir y volver a ejecutar. `1 -> 2` muestra el libro registrado: se cargó desde SQLite.
3. `5 -> 1` muestra la ruta del archivo `.db` y el conteo de registros por tabla.
4. `3 -> 1` crear el préstamo `P100` del libro `L010` al documento `10203040`; el libro queda `Disponible: False`.
5. Reiniciar la aplicación, `3 -> 4` registrar la devolución de `P100`; el libro vuelve a estar disponible.
