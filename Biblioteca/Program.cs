using System;
using System.Collections.Generic;
using Biblioteca.Data;
using Biblioteca.Exceptions;
using Biblioteca.Models;
using Biblioteca.Services;
using Biblioteca.Repositories;

class Program
{
    static Database database;
    static LibroService libroService;
    static UsuarioService usuarioService;
    static PrestamoService prestamoService;

    static void Main(string[] args)
    {
        try
        {
            database = new Database();
            database.Initialize();

            var libroRepository = new LibroRepository(database);
            var usuarioRepository = new UsuarioRepository(database);
            var prestamoRepository = new PrestamoRepository(database);

            libroService = new LibroService(libroRepository);
            usuarioService = new UsuarioService(usuarioRepository);
            prestamoService = new PrestamoService(prestamoRepository, libroRepository, usuarioRepository);

            CargarDatosIniciales();

            Console.WriteLine("========================================");
            Console.WriteLine("  SISTEMA DE BIBLIOTECA - CONSOLA C#");
            Console.WriteLine("========================================");
            Console.WriteLine($"Base de datos: {database.RutaArchivo}");
            ShowMainMenu();
        }
        catch (BibliotecaException ex)
        {
            Console.WriteLine($"[Error] {ex.Message}");
            Environment.ExitCode = 1;
        }
        catch (Microsoft.Data.Sqlite.SqliteException ex)
        {
            Console.WriteLine($"[Error de acceso a datos] {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    static void CargarDatosIniciales()
    {
        if (libroService.ObtenerTotalLibros() == 0)
        {
            Libro l1 = new Libro("978-84-415-4285-4", "C# Avanzado", "Jon Skeet", 2021, "Programación");
            Libro l2 = new Libro("978-0-13-235088-4", "Clean Code", "Robert C. Martin", 2008, "Ingeniería");
            libroService.CrearLibro(l1);
            libroService.CrearLibro(l2);
        }

        if (usuarioService.ObtenerTotalUsuarios() == 0)
        {
            Usuario u1 = new Usuario("10203040", "Ana Pérez", "ana@mail.com", "3001234567");
            Usuario u2 = new Usuario("50607080", "Carlos Ruiz", "carlos@mail.com", "3107654321") { Activo = false };
            usuarioService.CrearUsuario(u1);
            usuarioService.CrearUsuario(u2);
        }

        if (prestamoService.ObtenerTotalPrestamos() == 0)
        {
            Libro? libro = libroService.BuscarPorIsbn("978-84-415-4285-4");
            if (libro != null)
            {
                try
                {
                    prestamoService.RegistrarPrestamo(libro.Id, "10203040", 7);
                }
                catch (BibliotecaException)
                {
                }
            }
        }
    }

    static void ShowMainMenu()
    {
        string opcion = "";
        do
        {
            Console.Clear();
            Console.WriteLine("=== MENÚ PRINCIPAL ===");
            Console.WriteLine("1. Libros");
            Console.WriteLine("2. Usuarios");
            Console.WriteLine("3. Préstamos");
            Console.WriteLine("4. Búsquedas y reportes");
            Console.WriteLine("5. Persistencia SQLite");
            Console.WriteLine("6. Probar Objetos y Modelos");
            Console.WriteLine("7. Comparación Array vs List");
            Console.WriteLine("8. Salir");
            Console.Write("Seleccione una opción (1-8): ");

            opcion = Console.ReadLine();

            if (opcion == "1")
            {
                ShowBooksMenu();
            }
            else if (opcion == "2")
            {
                ShowUsersMenu();
            }
            else if (opcion == "3")
            {
                ShowLoansMenu();
            }
            else if (opcion == "4")
            {
                ShowSearchReportsMenu();
            }
            else if (opcion == "5")
            {
                ShowPersistenceMenu();
            }
            else if (opcion == "6")
            {
                ProbarModelosYObjetos();
            }
            else if (opcion == "7")
            {
                CompararArrayVsList();
            }
            else if (opcion == "8")
            {
                if (ConfirmExitAndSave())
                {
                    break;
                }
            }
            else
            {
                Console.WriteLine("\n[Error] Opción no válida. Ingrese un número del 1 al 8.");
                Console.WriteLine("Presione cualquier tecla para continuar...");
                Console.ReadKey();
            }

        } while (true);
    }

    static void ShowBooksMenu()
    {
        string opcion = "";
        do
        {
            Console.Clear();
            Console.WriteLine("=== MENÚ DE LIBROS ===");
            Console.WriteLine("1. Registrar libro");
            Console.WriteLine("2. Listar libros");
            Console.WriteLine("3. Ver detalle");
            Console.WriteLine("4. Actualizar libro");
            Console.WriteLine("5. Eliminar libro");
            Console.WriteLine("6. Volver");
            Console.Write("Seleccione opción (1-6): ");

            opcion = Console.ReadLine();

            if (opcion == "1") RegisterBook();
            else if (opcion == "2") ListBooksMenu();
            else if (opcion == "3") ViewBookDetail();
            else if (opcion == "4") UpdateBookMenu();
            else if (opcion == "5") DeleteBook();
            else if (opcion == "6") break;
            else Console.WriteLine("\n[Error] Opción inválida.");

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();

        } while (true);
    }

    static void ShowUsersMenu()
    {
        string opcion = "";
        do
        {
            Console.Clear();
            Console.WriteLine("=== MENÚ DE USUARIOS ===");
            Console.WriteLine("1. Registrar usuario");
            Console.WriteLine("2. Listar usuarios");
            Console.WriteLine("3. Ver detalle");
            Console.WriteLine("4. Actualizar usuario");
            Console.WriteLine("5. Eliminar usuario");
            Console.WriteLine("6. Volver");
            Console.Write("Seleccione opción (1-6): ");

            opcion = Console.ReadLine();

            if (opcion == "1") RegisterUser();
            else if (opcion == "2") ListUsers();
            else if (opcion == "3") ViewUserDetail();
            else if (opcion == "4") UpdateUserMenu();
            else if (opcion == "5") DeleteUser();
            else if (opcion == "6") break;
            else Console.WriteLine("\n[Error] Opción inválida.");

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();

        } while (true);
    }

    static void ShowLoansMenu()
    {
        string opcion = "";
        do
        {
            Console.Clear();
            Console.WriteLine("=== MENÚ DE PRÉSTAMOS ===");
            Console.WriteLine("1. Crear préstamo");
            Console.WriteLine("2. Listar préstamos");
            Console.WriteLine("3. Ver detalle de préstamo");
            Console.WriteLine("4. Registrar devolución");
            Console.WriteLine("5. Eliminar préstamo");
            Console.WriteLine("6. Volver");
            Console.Write("Seleccione opción (1-6): ");

            opcion = Console.ReadLine();

            if (opcion == "1") CreateLoan();
            else if (opcion == "2") ListLoansMenu();
            else if (opcion == "3") ViewLoanDetail();
            else if (opcion == "4") RegisterReturn();
            else if (opcion == "5") DeleteLoan();
            else if (opcion == "6") break;
            else Console.WriteLine("\n[Error] Opción inválida.");

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();

        } while (true);
    }

    static void ShowSearchReportsMenu()
    {
        string opcion = "";
        do
        {
            Console.Clear();
            Console.WriteLine("=== BÚSQUEDAS Y REPORTES ===");
            Console.WriteLine("1. Buscar libro");
            Console.WriteLine("2. Buscar usuario");
            Console.WriteLine("3. Menú de reportes");
            Console.WriteLine("4. Volver");
            Console.Write("Seleccione opción (1-4): ");

            opcion = Console.ReadLine();

            if (opcion == "1") SearchBook();
            else if (opcion == "2") SearchUser();
            else if (opcion == "3") ReportsMenu();
            else if (opcion == "4") break;
            else Console.WriteLine("\n[Error] Opción inválida.");

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();

        } while (true);
    }

    static void ShowPersistenceMenu()
    {
        string opcion = "";
        do
        {
            Console.Clear();
            Console.WriteLine("=== PERSISTENCIA SQLITE ===");
            Console.WriteLine("1. Verificar datos guardados");
            Console.WriteLine("2. Recargar datos desde base de datos");
            Console.WriteLine("3. Reiniciar datos");
            Console.WriteLine("4. Volver");
            Console.Write("Seleccione opción (1-4): ");

            opcion = Console.ReadLine();

            if (opcion == "1") SaveData();
            else if (opcion == "2") LoadData();
            else if (opcion == "3")
            {
                if (ConfirmResetData()) ResetData();
            }
            else if (opcion == "4") break;
            else Console.WriteLine("\n[Error] Opción inválida.");

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();

        } while (true);
    }

    static bool ConfirmResetData()
    {
        Console.Write("\n¿Está seguro de reiniciar los datos? (S/N): ");
        string rta = Console.ReadLine();
        if (rta != null && (rta.ToUpper() == "S" || rta.ToUpper() == "SI")) return true;
        Console.WriteLine("Operación cancelada.");
        return false;
    }

    static bool ConfirmExitAndSave()
    {
        Console.Write("\n¿Guardar antes de salir? (S/N): ");
        string rta = Console.ReadLine();
        if (rta != null && (rta.ToUpper() == "S" || rta.ToUpper() == "SI")) SaveData();
        Console.WriteLine("\nSaliendo del sistema. ¡Hasta luego!");
        return true;
    }

    static void ProbarModelosYObjetos()
    {
        Console.Clear();
        Console.WriteLine("=== PRUEBA DE OBJETOS Y MODELOS ===\n");

        IReadOnlyList<Libro> libros = libroService.ObtenerTodos();
        IReadOnlyList<Usuario> usuarios = usuarioService.ObtenerTodos();
        IReadOnlyList<Prestamo> prestamos = prestamoService.ObtenerTodos();

        Console.WriteLine("--- RESÚMENES DESDE SERVICIOS ---");
        foreach (Libro l in libros) Console.WriteLine(l.ResumenCorto());
        foreach (Usuario u in usuarios) Console.WriteLine(u.ResumenCorto());
        foreach (Prestamo p in prestamos) Console.WriteLine(p.ResumenCorto());

        Console.WriteLine("\n--- DETALLES COMPLETOS ---");
        foreach (Libro l in libros) Console.WriteLine(l.DetalleCompleto());
        foreach (Usuario u in usuarios) Console.WriteLine(u.DetalleCompleto());
        foreach (Prestamo p in prestamos) Console.WriteLine(p.DetalleCompleto());

        Console.WriteLine("\n--- VALIDACIONES DE ESTADOS Y MÉTODOS ---");
        foreach (Libro l in libros) Console.WriteLine($"Libro '{l.Titulo}' Disponible: {l.Disponible}");
        foreach (Usuario u in usuarios) Console.WriteLine($"Usuario '{u.Nombre}' Activo: {u.Activo}");
        foreach (Prestamo p in prestamos)
        {
            Console.WriteLine($"Préstamo #{p.Id} Estado: {p.Estado}");
            Console.WriteLine($"Préstamo #{p.Id} EstaVencido(): {p.EstaVencido()}");
            Console.WriteLine($"Préstamo #{p.Id} DiasTranscurridos(): {p.DiasTranscurridos()}");
        }

        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static void CompararArrayVsList()
    {
        Console.Clear();
        Console.WriteLine("=== COMPARACIÓN ARRAY VS LIST<T> ===\n");

        Console.WriteLine("1. EJEMPLO CON ARRAY (TAMAÑO FIJO):");
        string[] arregloLibros = new string[2];
        arregloLibros[0] = "Libro 1: C# Fundamentos";
        arregloLibros[1] = "Libro 2: Clean Code";

        for (int i = 0; i < arregloLibros.Length; i++)
        {
            Console.WriteLine($"   Array[{i}]: {arregloLibros[i]}");
        }
        Console.WriteLine("   -> El Array tiene tamaño fijo de 2 elementos. No se le pueden agregar más elementos dinámicamente.\n");

        Console.WriteLine("2. EJEMPLO CON LIST<T> (TAMAÑO DINÁMICO):");
        List<string> listaLibros = new List<string>();
        listaLibros.Add("Libro 1: C# Fundamentos");
        listaLibros.Add("Libro 2: Clean Code");
        listaLibros.Add("Libro 3: Patrones de Diseño");

        foreach (string item in listaLibros)
        {
            Console.WriteLine($"   List: {item}");
        }
        Console.WriteLine($"   -> La List<T> creció automáticamente a {listaLibros.Count} elementos usando .Add().");

        Console.WriteLine("\n--- EXPLICACIÓN DE DIFERENCIAS ---");
        Console.WriteLine("- ARRAY: Estructura de tamaño estático definido al instanciar. Acceso rápido por índice, pero requiere crear un nuevo array si se necesita cambiar su capacidad.");
        Console.WriteLine("- LIST<T>: Colección genérica dinámica de la capa System.Collections.Generic. Permite agregar (.Add), eliminar (.Remove), buscar y ordenar elementos fácilmente sin preocuparse por el tamaño de memoria previo.");

        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static void RegisterBook()
    {
        Console.WriteLine("\n--- REGISTRAR LIBRO (SQLITE) ---");
        Console.Write("ISBN: ");
        string isbn = Console.ReadLine() ?? "";
        Console.Write("Título: ");
        string titulo = Console.ReadLine() ?? "";
        Console.Write("Autor: ");
        string autor = Console.ReadLine() ?? "";
        Console.Write("Año: ");
        int.TryParse(Console.ReadLine(), out int anio);
        Console.Write("Categoría: ");
        string categoria = Console.ReadLine() ?? "";

        try
        {
            Libro nuevo = libroService.CrearLibro(new Libro(isbn, titulo, autor, anio, categoria));
            Console.WriteLine($"\n[Libro registrado en SQLite con ID {nuevo.Id}]");
            Console.WriteLine(nuevo.DetalleCompleto());
            Console.WriteLine($"Total libros registrados: {libroService.ObtenerTotalLibros()}");
        }
        catch (BibliotecaException ex)
        {
            Console.WriteLine($"\n[Error] {ex.Message}");
        }
    }

    static void ListBooksMenu()
    {
        string op = "";
        do
        {
            Console.Clear();
            Console.WriteLine("=== LISTAR LIBROS ===");
            Console.WriteLine("1. Listar todos");
            Console.WriteLine("2. Listar disponibles");
            Console.WriteLine("3. Listar prestados");
            Console.WriteLine("4. Ordenar por título");
            Console.WriteLine("5. Ordenar por año");
            Console.WriteLine("6. Volver");
            Console.Write("Seleccione opción (1-6): ");
            op = Console.ReadLine();

            if (op == "1") ListBooksAll();
            else if (op == "2") ListBooksAvailable();
            else if (op == "3") ListBooksBorrowed();
            else if (op == "4") ListBooksOrderedByTitle();
            else if (op == "5") ListBooksOrderedByYear();
            else if (op == "6") break;
            else Console.WriteLine("\nOpción inválida.");

            Console.WriteLine("\nPresione cualquier tecla...");
            Console.ReadKey();
        } while (true);
    }

    static void ListBooksAll()
    {
        Console.WriteLine("\n--- TODOS LOS LIBROS EN BIBLIOTECA ---");
        IReadOnlyList<Libro> lista = libroService.ObtenerTodos();
        foreach (Libro l in lista)
        {
            Console.WriteLine(l.DetalleCompleto());
        }
    }

    static void ListBooksAvailable()
    {
        Console.WriteLine("\n--- LIBROS DISPONIBLES ---");
        List<Libro> lista = libroService.ObtenerDisponibles();
        foreach (Libro l in lista)
        {
            Console.WriteLine(l.DetalleCompleto());
        }
    }

    static void ListBooksBorrowed()
    {
        Console.WriteLine("\n--- LIBROS PRESTADOS ---");
        List<Libro> lista = libroService.ObtenerPrestados();
        foreach (Libro l in lista)
        {
            Console.WriteLine(l.DetalleCompleto());
        }
    }

    static void ListBooksOrderedByTitle()
    {
        Console.WriteLine("\n--- LIBROS ORDENADOS POR TÍTULO ---");
        List<Libro> lista = libroService.OrdenarPorTitulo();
        foreach (Libro l in lista)
        {
            Console.WriteLine(l.DetalleCompleto());
        }
    }

    static void ListBooksOrderedByYear()
    {
        Console.WriteLine("\n--- LIBROS ORDENADOS POR AÑO ---");
        List<Libro> lista = libroService.OrdenarPorAnio();
        foreach (Libro l in lista)
        {
            Console.WriteLine(l.DetalleCompleto());
        }
    }

    static void ViewBookDetail()
    {
        long id = LeerId("\nIngrese ID del libro: ");
        if (id <= 0)
        {
            return;
        }

        Libro? l = libroService.BuscarPorId(id);
        if (l != null)
        {
            Console.WriteLine(l.DetalleCompleto());
        }
        else
        {
            Console.WriteLine("Libro no encontrado.");
        }
    }

    static void UpdateBookMenu()
    {
        long id = LeerId("\nIngrese ID del libro a actualizar: ");
        if (id <= 0)
        {
            return;
        }

        Libro? l = libroService.BuscarPorId(id);
        if (l == null)
        {
            Console.WriteLine("Libro no encontrado.");
            return;
        }

        Console.Write("Ingrese nuevo título: ");
        string titulo = Console.ReadLine() ?? "";
        if (!string.IsNullOrWhiteSpace(titulo))
        {
            l.Titulo = titulo;
        }

        try
        {
            libroService.ActualizarLibro(l);
            Console.WriteLine("Libro actualizado:");
            Console.WriteLine(l.DetalleCompleto());
        }
        catch (BibliotecaException ex)
        {
            Console.WriteLine($"[Error] {ex.Message}");
        }
    }

    static void DeleteBook()
    {
        long id = LeerId("\nIngrese ID del libro a eliminar: ");
        if (id <= 0)
        {
            return;
        }

        try
        {
            if (libroService.EliminarLibro(id))
            {
                Console.WriteLine($"Libro {id} eliminado con éxito de SQLite.");
            }
            else
            {
                Console.WriteLine($"No se pudo eliminar el libro {id}.");
            }
        }
        catch (BibliotecaException ex)
        {
            Console.WriteLine($"[Error] {ex.Message}");
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            Console.WriteLine($"[Error] No se puede eliminar el libro {id} porque tiene préstamos registrados.");
        }
    }

    static long LeerId(string mensaje)
    {
        Console.Write(mensaje);
        if (!long.TryParse(Console.ReadLine(), out long id) || id <= 0)
        {
            Console.WriteLine("ID inválido: debe ser un número mayor que cero.");
            return 0;
        }

        return id;
    }

    static void RegisterUser()
    {
        Console.WriteLine("\n--- REGISTRAR USUARIO (SQLITE) ---");
        Console.Write("Documento: ");
        string documento = Console.ReadLine() ?? "";
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine() ?? "";
        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";
        Console.Write("Teléfono: ");
        string telefono = Console.ReadLine() ?? "";

        try
        {
            Usuario nuevo = usuarioService.CrearUsuario(new Usuario(documento, nombre, email, telefono));
            Console.WriteLine($"\n[Usuario registrado en SQLite con ID {nuevo.Id}]");
            Console.WriteLine(nuevo.DetalleCompleto());
            Console.WriteLine($"Total usuarios registrados: {usuarioService.ObtenerTotalUsuarios()}");
        }
        catch (BibliotecaException ex)
        {
            Console.WriteLine($"\n[Error] {ex.Message}");
        }
    }

    static void ListUsers()
    {
        Console.WriteLine("\n--- TODOS LOS USUARIOS ---");
        IReadOnlyList<Usuario> lista = usuarioService.ObtenerTodos();
        foreach (Usuario u in lista)
        {
            Console.WriteLine(u.DetalleCompleto());
        }
    }

    static void ViewUserDetail()
    {
        Console.Write("\nIngrese Documento de usuario: ");
        string doc = Console.ReadLine();
        Usuario u = usuarioService.BuscarPorDocumento(doc);
        if (u != null)
        {
            Console.WriteLine(u.DetalleCompleto());
        }
        else
        {
            Console.WriteLine("Usuario no encontrado.");
        }
    }

    static void UpdateUserMenu()
    {
        Console.Write("\nIngrese Documento del usuario a actualizar: ");
        string doc = Console.ReadLine();
        Usuario u = usuarioService.BuscarPorDocumento(doc);
        if (u != null)
        {
            Console.Write("Ingrese nuevo nombre: ");
            string nombre = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                u.Nombre = nombre;
            }

            try
            {
                usuarioService.ActualizarUsuario(u);
                Console.WriteLine("Usuario actualizado:");
                Console.WriteLine(u.DetalleCompleto());
            }
            catch (BibliotecaException ex)
            {
                Console.WriteLine($"[Error] {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Usuario no encontrado.");
        }
    }

    static void DeleteUser()
    {
        Console.Write("\nIngrese Documento del usuario a eliminar: ");
        string doc = Console.ReadLine();
        try
        {
            bool eliminado = usuarioService.EliminarUsuario(doc);
            if (eliminado)
            {
                Console.WriteLine($"Usuario '{doc}' eliminado con éxito de SQLite.");
            }
            else
            {
                Console.WriteLine($"No se pudo eliminar el usuario '{doc}'.");
            }
        }
        catch (BibliotecaException ex)
        {
            Console.WriteLine($"[Error] {ex.Message}");
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            Console.WriteLine($"[Error] No se puede eliminar el usuario '{doc}' porque tiene préstamos registrados.");
        }
    }

    static void CreateLoan()
    {
        Console.WriteLine("\n--- CREAR PRÉSTAMO (SQLITE) ---");
        long libroId = LeerId("ID del libro: ");
        if (libroId <= 0)
        {
            return;
        }

        Console.Write("Documento del usuario: ");
        string documento = Console.ReadLine() ?? "";
        Console.Write("Días de préstamo (Enter para 7): ");
        if (!int.TryParse(Console.ReadLine(), out int dias))
        {
            dias = 7;
        }

        try
        {
            Prestamo nuevo = prestamoService.RegistrarPrestamo(libroId, documento, dias);
            Console.WriteLine($"\n[Préstamo {nuevo.Id} registrado en SQLite]");
            Console.WriteLine(nuevo.DetalleCompleto());
        }
        catch (BibliotecaException ex)
        {
            Console.WriteLine($"\n[Error] {ex.Message}");
        }
    }

    static void ListLoansMenu()
    {
        string op = "";
        do
        {
            Console.Clear();
            Console.WriteLine("=== LISTAR PRÉSTAMOS ===");
            Console.WriteLine("1. Todos");
            Console.WriteLine("2. Activos");
            Console.WriteLine("3. Devueltos");
            Console.WriteLine("4. Vencidos");
            Console.WriteLine("5. Volver");
            Console.Write("Seleccione opción (1-5): ");
            op = Console.ReadLine();

            if (op == "1") ListLoansAll();
            else if (op == "2") ListLoansActive();
            else if (op == "3") ListLoansClosed();
            else if (op == "4") ReportOverdue();
            else if (op == "5") break;
            else Console.WriteLine("\nOpción inválida.");

            Console.WriteLine("\nPresione cualquier tecla...");
            Console.ReadKey();
        } while (true);
    }

    static void ListLoansAll()
    {
        Console.WriteLine("\n--- TODOS LOS PRÉSTAMOS ---");
        IReadOnlyList<Prestamo> lista = prestamoService.ObtenerTodos();
        foreach (Prestamo p in lista)
        {
            Console.WriteLine(p.DetalleCompleto());
        }
    }

    static void ListLoansActive()
    {
        Console.WriteLine("\n--- PRÉSTAMOS ACTIVOS ---");
        List<Prestamo> lista = prestamoService.ObtenerActivos();
        foreach (Prestamo p in lista)
        {
            Console.WriteLine(p.DetalleCompleto());
        }
    }

    static void ListLoansClosed()
    {
        Console.WriteLine("\n--- PRÉSTAMOS DEVUELTOS ---");
        List<Prestamo> lista = prestamoService.ObtenerDevueltos();
        foreach (Prestamo p in lista)
        {
            Console.WriteLine(p.DetalleCompleto());
        }
    }

    static void ViewLoanDetail()
    {
        long id = LeerId("\nIngrese ID Préstamo: ");
        if (id <= 0)
        {
            return;
        }

        Prestamo? p = prestamoService.BuscarPorId(id);
        if (p != null)
        {
            Console.WriteLine(p.DetalleCompleto());
        }
        else
        {
            Console.WriteLine("Préstamo no encontrado.");
        }
    }

    static void RegisterReturn()
    {
        long id = LeerId("\nIngrese ID Préstamo a devolver: ");
        if (id <= 0)
        {
            return;
        }

        try
        {
            Prestamo prestamo = prestamoService.RegistrarDevolucion(id);
            Console.WriteLine("\n[Devolución registrada en SQLite]");
            Console.WriteLine(prestamo.DetalleCompleto());
        }
        catch (BibliotecaException ex)
        {
            Console.WriteLine($"[Error] {ex.Message}");
        }
    }

    static void DeleteLoan()
    {
        long id = LeerId("\nIngrese ID Préstamo a eliminar: ");
        if (id <= 0)
        {
            return;
        }

        try
        {
            if (prestamoService.EliminarPrestamo(id))
            {
                Console.WriteLine($"Préstamo {id} eliminado de SQLite.");
            }
            else
            {
                Console.WriteLine("Préstamo no encontrado.");
            }
        }
        catch (BibliotecaException ex)
        {
            Console.WriteLine($"[Error] {ex.Message}");
        }
    }

    static void SearchBook()
    {
        Console.Write("\nIngrese término de búsqueda (título, autor, ISBN o categoría): ");
        string term = Console.ReadLine() ?? "";
        List<Libro> resultados = libroService.BuscarPorCriterio(term);
        Console.WriteLine($"Resultados encontrados: {resultados.Count}");
        foreach (Libro l in resultados)
        {
            Console.WriteLine(l.DetalleCompleto());
        }
    }

    static void SearchUser()
    {
        Console.Write("\nIngrese término de búsqueda para usuario: ");
        string term = Console.ReadLine();
        List<Usuario> resultados = usuarioService.BuscarPorNombre(term);
        Console.WriteLine($"Resultados encontrados: {resultados.Count}");
        foreach (Usuario u in resultados)
        {
            Console.WriteLine(u.DetalleCompleto());
        }
    }

    static void ReportsMenu()
    {
        string op = "";
        do
        {
            Console.Clear();
            Console.WriteLine("=== MENÚ DE REPORTES ===");
            Console.WriteLine("1. Reporte por usuario");
            Console.WriteLine("2. Reporte por libro");
            Console.WriteLine("3. Reporte de vencidos");
            Console.WriteLine("4. Reporte resumen (KPIs)");
            Console.WriteLine("5. Volver");
            Console.Write("Seleccione opción (1-5): ");
            op = Console.ReadLine();

            if (op == "1") ReportByUser();
            else if (op == "2") ReportByBook();
            else if (op == "3") ReportOverdue();
            else if (op == "4") ReportSummary();
            else if (op == "5") break;
            else Console.WriteLine("\nOpción inválida.");

            Console.WriteLine("\nPresione cualquier tecla...");
            Console.ReadKey();
        } while (true);
    }

    static void ReportByUser()
    {
        Console.Write("\nIngrese Documento de Usuario: ");
        string doc = Console.ReadLine();
        Usuario u = usuarioService.BuscarPorDocumento(doc);
        if (u != null)
        {
            Console.WriteLine(u.DetalleCompleto());
        }
        else
        {
            Console.WriteLine("Usuario no encontrado.");
        }
    }

    static void ReportByBook()
    {
        Console.Write("\nIngrese ISBN del libro: ");
        string isbn = Console.ReadLine() ?? "";
        Libro? l = libroService.BuscarPorIsbn(isbn);
        if (l != null)
        {
            Console.WriteLine(l.DetalleCompleto());
        }
        else
        {
            Console.WriteLine("Libro no encontrado.");
        }
    }

    static void ReportOverdue()
    {
        Console.WriteLine("\n--- PRÉSTAMOS VENCIDOS ---");
        List<Prestamo> vencidos = prestamoService.ObtenerVencidos();
        Console.WriteLine($"Total vencidos: {vencidos.Count}");
        foreach (Prestamo p in vencidos)
        {
            Console.WriteLine(p.DetalleCompleto());
        }
    }

    static void ReportSummary()
    {
        Console.WriteLine("\n=== ESTADÍSTICAS Y KPIs DE SERVICIOS (SQLITE) ===");
        Console.WriteLine($"[Libros] Total: {libroService.ObtenerTotalLibros()} | Disponibles: {libroService.ObtenerTotalDisponibles()} | Prestados: {libroService.ObtenerTotalPrestados()}");
        Console.WriteLine($"[Usuarios] Total: {usuarioService.ObtenerTotalUsuarios()} | Activos: {usuarioService.ObtenerTotalActivos()} | Inactivos: {usuarioService.ObtenerTotalInactivos()}");
        Console.WriteLine($"[Préstamos] Total: {prestamoService.ObtenerTotalPrestamos()} | Activos: {prestamoService.ObtenerTotalActivos()} | Devueltos: {prestamoService.ObtenerTotalDevueltos()} | Vencidos: {prestamoService.ObtenerTotalVencidos()}");
        Console.WriteLine($"[Préstamos] Promedio días de préstamo: {prestamoService.ObtenerPromedioDiasPrestamo():F1} días");
    }

    static void SaveData()
    {
        Console.WriteLine("\n--- PERSISTENCIA SQLITE ---");
        Console.WriteLine($"Archivo de base de datos: {database.RutaArchivo}");
        Console.WriteLine("Todos los datos se guardan automáticamente en SQLite cada vez que se registra, actualiza o elimina un registro.");
        Console.WriteLine($"Libros en la base de datos: {libroService.ObtenerTotalLibros()} (disponibles: {libroService.ObtenerTotalDisponibles()})");
        Console.WriteLine($"Usuarios en la base de datos: {usuarioService.ObtenerTotalUsuarios()} (activos: {usuarioService.ObtenerTotalActivos()})");
        Console.WriteLine($"Préstamos en la base de datos: {prestamoService.ObtenerTotalPrestamos()} (activos: {prestamoService.ObtenerTotalActivos()})");
    }

    static void LoadData()
    {
        Console.WriteLine("\n--- RECARGAR DESDE SQLITE ---");
        Console.WriteLine($"Libros leídos desde SQLite: {libroService.ObtenerTotalLibros()}");
        Console.WriteLine($"Usuarios leídos desde SQLite: {usuarioService.ObtenerTotalUsuarios()}");
        Console.WriteLine($"Préstamos leídos desde SQLite: {prestamoService.ObtenerTotalPrestamos()}");
    }

    static void ResetData()
    {
        Console.WriteLine("\n--- REINICIAR DATOS EN SQLITE ---");
        using (var connection = database.GetConnection())
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "DELETE FROM prestamos; DELETE FROM libros; DELETE FROM usuarios;";
            cmd.ExecuteNonQuery();
        }

        CargarDatosIniciales();
        Console.WriteLine("¡Datos del sistema reiniciados con éxito en SQLite!");
    }
}
