using BibliotecaSena.Models;
using BibliotecaSena.Services;
using BibliotecaSena.Data;
using BibliotecaSena.Repositories;
using Microsoft.Data.Sqlite;

Database database;
try
{
    database = new Database();
    database.Initialize();
}
catch (Exception ex)
{
    Console.WriteLine("Error al iniciar SQLite: " + ex.Message);
    return;
}
LibroService libroService = new LibroService(new LibroRepository(database));
UsuarioService usuarioService = new UsuarioService(new UsuarioRepository(database));
PrestamoService prestamoService = new PrestamoService(new PrestamoRepository(database));

string opcion = "";

while (opcion != "0")
{
    Console.Clear();

    Console.WriteLine("===== SISTEMA DE BIBLIOTECA =====");
    Console.WriteLine("1. Gestionar libros");
    Console.WriteLine("2. Gestionar usuarios");
    Console.WriteLine("3. Gestionar préstamos");
    Console.WriteLine("4. Ver estadísticas");
    Console.WriteLine("5. Comparación Array vs List");
    Console.WriteLine("0. Salir");

    Console.Write("Seleccione una opción: ");
    opcion = Console.ReadLine() ?? "0";

    try
    {
    switch (opcion)
    {
        case "1":
            MenuLibros();
            break;

        case "2":
            MenuUsuarios();
            break;

        case "3":
            MenuPrestamos();
            break;

        case "4":
            MostrarEstadisticas();
            break;

        case "5":
            CompararArrayList();
            break;

        case "0":
            Console.WriteLine("Hasta pronto.");
            break;

        default:
            Console.WriteLine("Opción incorrecta.");
            Pausa();
            break;
    }
    }
    catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == 2067)
    {
        Console.WriteLine("El ISBN o documento ya existe."); Pausa();
    }
    catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
    {
        Console.WriteLine("La operación incumple una restricción de la base de datos."); Pausa();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex.Message); Pausa();
    }
}

// MENÚ DE LIBROS
void MenuLibros()
{
    Console.Clear();

    Console.WriteLine("===== LIBROS =====");
    Console.WriteLine("1. Mostrar todos");
    Console.WriteLine("2. Buscar por título");
    Console.WriteLine("3. Buscar por autor");
    Console.WriteLine("4. Ordenar por título");
    Console.WriteLine("5. Ordenar por año");
    Console.WriteLine("6. Eliminar libro");
    Console.WriteLine("7. Agregar libro");
    Console.WriteLine("8. Buscar por ISBN");
    Console.WriteLine("9. Actualizar libro");
    Console.WriteLine("0. Regresar");

    Console.Write("Opción: ");
    string op = Console.ReadLine() ?? "";

    switch (op)
    {
        case "1":
            MostrarLibros(libroService.ObtenerTodos());
            break;

        case "2":
            Console.Write("Ingrese el título: ");
            string titulo = Console.ReadLine() ?? "";

            MostrarLibros(
                libroService.BuscarPorTitulo(titulo));
            break;

        case "3":
            Console.Write("Ingrese el autor: ");
            string autor = Console.ReadLine() ?? "";

            MostrarLibros(
                libroService.BuscarPorAutor(autor));
            break;

        case "4":
            MostrarLibros(
                libroService.OrdenarPorTitulo());
            break;

        case "5":
            MostrarLibros(
                libroService.OrdenarPorAnio());
            break;

        case "6":
            Console.Write("ID del libro: ");

            if (int.TryParse(Console.ReadLine(), out int id))
            {
                if (libroService.EliminarLibro(id))
                    Console.WriteLine("Libro eliminado.");
                else
                    Console.WriteLine(
                        "Libro inexistente o prestado.");
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            break;

        case "7":
            AgregarLibro();
            break;

        case "8":
            var encontrado = libroService.BuscarPorIsbn(Leer("ISBN"));
            Console.WriteLine(encontrado?.DetalleCompleto() ?? "Libro no encontrado.");
            break;
        case "9":
            EditarLibro();
            break;
        case "0":
            return;

        default:
            Console.WriteLine("Opción incorrecta.");
            break;
    }

    Pausa();
}

// AGREGAR LIBRO
void AgregarLibro()
{
    var libro = new Libro();
    LeerLibro(libro);
    libroService.AgregarLibro(libro);
    Console.WriteLine($"Libro agregado. ID: {libro.Id}");
}
void LeerLibro(Libro libro)
{
    libro.Isbn = Leer("ISBN");
    libro.Titulo = Leer("Título");
    libro.Autor = Leer("Autor");
    libro.AnioPublicacion = LeerEntero("Año");
}
void EditarLibro()
{
    var libro = libroService.BuscarPorId(LeerEntero("ID"));
    if (libro == null) { Console.WriteLine("Libro no encontrado."); return; }
    LeerLibro(libro);
    Console.WriteLine(libroService.ActualizarLibro(libro) ? "Libro actualizado." : "No se pudo actualizar.");
}

// MOSTRAR LIBROS
void MostrarLibros(List<Libro> libros)
{
    if (libros.Count == 0)
    {
        Console.WriteLine("No se encontraron libros.");
        return;
    }

    foreach (Libro libro in libros)
    {
        Console.WriteLine(libro.DetalleCompleto());
        Console.WriteLine("-----------------------");
    }
}

// MENÚ DE USUARIOS
void MenuUsuarios()
{
    Console.Clear();

    Console.WriteLine("===== USUARIOS =====");
    Console.WriteLine("1. Mostrar todos");
    Console.WriteLine("2. Buscar por nombre");
    Console.WriteLine("3. Ordenar por nombre");
    Console.WriteLine("4. Desactivar usuario");
    Console.WriteLine("5. Agregar usuario");
    Console.WriteLine("6. Buscar por documento");
    Console.WriteLine("7. Actualizar usuario");
    Console.WriteLine("8. Eliminar usuario definitivamente");
    Console.WriteLine("0. Regresar");

    Console.Write("Opción: ");
    string op = Console.ReadLine() ?? "";

    switch (op)
    {
        case "1":
            MostrarUsuarios(
                usuarioService.ObtenerTodos());
            break;

        case "2":
            Console.Write("Ingrese el nombre: ");
            string nombre = Console.ReadLine() ?? "";

            MostrarUsuarios(
                usuarioService.BuscarPorNombre(nombre));
            break;

        case "3":
            MostrarUsuarios(
                usuarioService.OrdenarPorNombre());
            break;

        case "4":
            Console.Write("ID del usuario: ");

            if (int.TryParse(Console.ReadLine(), out int id))
            {
                if (usuarioService.EliminarUsuario(id))
                    Console.WriteLine("Usuario desactivado.");
                else
                    Console.WriteLine(
                        "Usuario inexistente o inactivo.");
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            break;

        case "5":
            AgregarUsuario();
            break;

        case "6":
            var encontrado = usuarioService.BuscarPorDocumento(Leer("Documento"));
            Console.WriteLine(encontrado?.DetalleCompleto() ?? "Usuario no encontrado.");
            break;
        case "7":
            EditarUsuario();
            break;
        case "8":
            Console.WriteLine(usuarioService.EliminarDefinitivamente(LeerEntero("ID")) ? "Usuario eliminado." : "No se pudo eliminar (puede tener préstamos).");
            break;
        case "0":
            return;

        default:
            Console.WriteLine("Opción incorrecta.");
            break;
    }

    Pausa();
}

// AGREGAR USUARIO
void AgregarUsuario()
{
    var usuario = new Usuario();
    LeerUsuario(usuario);
    usuarioService.AgregarUsuario(usuario);
    Console.WriteLine($"Usuario agregado. ID: {usuario.Id}");
}
void LeerUsuario(Usuario usuario)
{
    usuario.Documento = Leer("Documento");
    usuario.Nombre = Leer("Nombre");
    usuario.Contacto = Leer("Contacto");
}
void EditarUsuario()
{
    var usuario = usuarioService.BuscarPorId(LeerEntero("ID"));
    if (usuario == null) { Console.WriteLine("Usuario no encontrado."); return; }
    LeerUsuario(usuario);
    Console.WriteLine(usuarioService.ActualizarUsuario(usuario) ? "Usuario actualizado." : "No se pudo actualizar.");
}

// MOSTRAR USUARIOS
void MostrarUsuarios(List<Usuario> usuarios)
{
    if (usuarios.Count == 0)
    {
        Console.WriteLine("No se encontraron usuarios.");
        return;
    }

    foreach (Usuario usuario in usuarios)
    {
        Console.WriteLine(usuario.DetalleCompleto());
        Console.WriteLine("-----------------------");
    }
}

// MENÚ DE PRÉSTAMOS
void MenuPrestamos()
{
    Console.Clear();

    Console.WriteLine("===== PRÉSTAMOS =====");
    Console.WriteLine("1. Mostrar todos");
    Console.WriteLine("2. Buscar por ID");
    Console.WriteLine("3. Buscar por estado");
    Console.WriteLine("4. Ordenar por fecha límite");
    Console.WriteLine("5. Registrar devolución");
    Console.WriteLine("6. Eliminar préstamo devuelto");
    Console.WriteLine("7. Agregar préstamo");
    Console.WriteLine("8. Actualizar plazo del préstamo");
    Console.WriteLine("0. Regresar");

    Console.Write("Opción: ");
    string op = Console.ReadLine() ?? "";

    switch (op)
    {
        case "1":
            MostrarPrestamos(
                prestamoService.ObtenerTodos());
            break;

        case "2":
            Console.Write("ID del préstamo: ");

            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Prestamo? prestamo =
                    prestamoService.BuscarPorId(id);

                if (prestamo != null)
                    Console.WriteLine(
                        prestamo.DetalleCompleto());
                else
                    Console.WriteLine("Préstamo no encontrado.");
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            break;

        case "3":
            Console.WriteLine("0. Activo");
            Console.WriteLine("1. Devuelto");
            Console.WriteLine("2. Vencido");

            Console.Write("Estado: ");

            if (int.TryParse(Console.ReadLine(),
                out int estado) &&
                estado >= 0 && estado <= 2)
            {
                MostrarPrestamos(
                    prestamoService.BuscarPorEstado(
                        (EstadoPrestamo)estado));
            }
            else
            {
                Console.WriteLine("Estado inválido.");
            }
            break;

        case "4":
            MostrarPrestamos(
                prestamoService.OrdenarPorFechaLimite());
            break;

        case "5":
            Console.Write("ID del préstamo: ");

            if (int.TryParse(Console.ReadLine(),
                out int idDevolver))
            {
                if (prestamoService.DevolverPrestamo(idDevolver))
                    Console.WriteLine("Devolución registrada.");
                else
                    Console.WriteLine("No se pudo devolver.");
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            break;

        case "6":
            Console.Write("ID del préstamo: ");

            if (int.TryParse(Console.ReadLine(),
                out int idEliminar))
            {
                if (prestamoService.EliminarPrestamo(idEliminar))
                    Console.WriteLine("Préstamo eliminado.");
                else
                    Console.WriteLine("No se pudo eliminar.");
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            break;

        case "7":
            AgregarPrestamo();
            break;

        case "8":
            EditarPrestamo();
            break;
        case "0":
            return;

        default:
            Console.WriteLine("Opción incorrecta.");
            break;
    }

    Pausa();
}

// AGREGAR PRÉSTAMO
void AgregarPrestamo()
{
    var libro = libroService.BuscarPorId(LeerEntero("ID del libro"));
    var usuario = usuarioService.BuscarPorId(LeerEntero("ID del usuario"));
    if (libro == null || usuario == null) { Console.WriteLine("Libro o usuario no encontrado."); return; }
    var ahora = DateTime.Now;
    var prestamo = new Prestamo(0, libro, usuario, ahora, ahora.AddDays(14));
    prestamoService.AgregarPrestamo(prestamo);
    Console.WriteLine($"Préstamo registrado. ID: {prestamo.Id}");
}
void EditarPrestamo()
{
    var prestamo = prestamoService.BuscarPorId(LeerEntero("ID del préstamo"));
    if (prestamo == null) { Console.WriteLine("Préstamo no encontrado."); return; }
    prestamo.FechaVencimiento = prestamo.FechaPrestamo.AddDays(LeerEntero("Días de plazo desde el inicio"));
    Console.WriteLine(prestamoService.ActualizarPrestamo(prestamo) ? "Plazo actualizado." : "No se pudo actualizar.");
}

// MOSTRAR PRÉSTAMOS
void MostrarPrestamos(List<Prestamo> prestamos)
{
    if (prestamos.Count == 0)
    {
        Console.WriteLine("No se encontraron préstamos.");
        return;
    }

    foreach (Prestamo prestamo in prestamos)
    {
        Console.WriteLine(prestamo.DetalleCompleto());
        Console.WriteLine("-----------------------");
    }
}

// KPIs
void MostrarEstadisticas()
{
    Console.Clear();

    Console.WriteLine("===== ESTADÍSTICAS =====");

    Console.WriteLine("\nLIBROS");
    Console.WriteLine("Total: " +
        libroService.TotalLibros());

    Console.WriteLine("Disponibles: " +
        libroService.LibrosDisponibles());

    Console.WriteLine("Prestados: " +
        libroService.LibrosPrestados());

    Console.WriteLine("\nUSUARIOS");
    Console.WriteLine("Total: " +
        usuarioService.TotalUsuarios());

    Console.WriteLine("Activos: " +
        usuarioService.UsuariosActivos());

    Console.WriteLine("Inactivos: " +
        usuarioService.UsuariosInactivos());

    Console.WriteLine("\nPRÉSTAMOS");
    Console.WriteLine("Total: " +
        prestamoService.TotalPrestamos());

    Console.WriteLine("Activos: " +
        prestamoService.PrestamosActivos());

    Console.WriteLine("Vencidos: " +
        prestamoService.PrestamosVencidos());

    Console.WriteLine("Devueltos: " +
        prestamoService.PrestamosDevueltos());

    Console.WriteLine("Promedio de días: " +
        prestamoService.PromedioDiasPrestamo().ToString("F2"));

    Pausa();
}

// COMPARACIÓN ARRAY VS LIST
void CompararArrayList()
{
    var lista = libroService.ObtenerTodos();
    Libro[] arreglo = lista.ToArray();
    Console.WriteLine("Array: tamaño fijo. Cantidad: " + arreglo.Length);
    Console.WriteLine("List: tamaño dinámico. Cantidad: " + lista.Count);
    Pausa();
}
string Leer(string campo)
{
    Console.Write(campo + ": ");
    return (Console.ReadLine() ?? "").Trim();
}
int LeerEntero(string campo)
{
    if (!int.TryParse(Leer(campo), out int numero) || numero <= 0)
        throw new ArgumentException(campo + " debe ser un entero positivo.");
    return numero;
}

// PAUSA
void Pausa()
{
    Console.WriteLine("\nPresiona Enter para continuar...");
    Console.ReadLine();
}
