using System.Globalization;
using BibliotecaSena.Models;
using Microsoft.Data.Sqlite;

namespace BibliotecaSena.Repositories;

public class PrestamoRepository : IPrestamoRepository
{
    private readonly string _connectionString;

    private const string BaseSelectSql = """
        SELECT p.id,
               p.fecha_prestamo,
               p.fecha_vencimiento,
               p.fecha_devolucion,
               p.estado,
               l.id,
               l.titulo,
               l.autor,
               l.anio_publicacion,
               l.disponible,
               l.isbn,
               u.id,
               u.documento,
               u.nombre,
               u.contacto,
               u.activo
        FROM prestamos p
        INNER JOIN libros l ON p.libro_id = l.id
        INNER JOIN usuarios u ON p.usuario_id = u.id
        """;

    public PrestamoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public long Crear(Prestamo prestamo)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_vencimiento, fecha_devolucion, estado)
            VALUES ($libro_id, $usuario_id, $fecha_prestamo, $fecha_vencimiento, $fecha_devolucion, $estado)
            RETURNING id;
            """;

        AgregarParametrosEscritura(command, prestamo, incluirId: false);

        var result = command.ExecuteScalar();
        return result is long id ? id : Convert.ToInt64(result);
    }

    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        var prestamos = new List<Prestamo>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = BaseSelectSql + ";";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            prestamos.Add(MapearPrestamo(reader));
        }

        return prestamos;
    }

    public Prestamo? ObtenerPorId(long id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = BaseSelectSql + " WHERE p.id = $id;";
        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearPrestamo(reader) : null;
    }

    public bool Actualizar(Prestamo prestamo)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE prestamos
            SET libro_id = $libro_id,
                usuario_id = $usuario_id,
                fecha_prestamo = $fecha_prestamo,
                fecha_vencimiento = $fecha_vencimiento,
                fecha_devolucion = $fecha_devolucion,
                estado = $estado
            WHERE id = $id;
            """;

        AgregarParametrosEscritura(command, prestamo, incluirId: true);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(long id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM prestamos WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public int ContarActivos()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*)
            FROM prestamos
            WHERE fecha_devolucion IS NULL
              AND julianday(fecha_vencimiento) >= julianday('now');
            """;

        var result = command.ExecuteScalar();
        return result is null or DBNull ? 0 : Convert.ToInt32(result);
    }

    private static void AgregarParametrosEscritura(SqliteCommand command, Prestamo prestamo, bool incluirId)
    {
        if (incluirId)
        {
            command.Parameters.AddWithValue("$id", prestamo.Id);
        }

        command.Parameters.AddWithValue("$libro_id", prestamo.Libro.Id);
        command.Parameters.AddWithValue("$usuario_id", prestamo.Usuario.Id);
        command.Parameters.AddWithValue("$fecha_prestamo", prestamo.FechaPrestamo.ToString("O"));
        command.Parameters.AddWithValue("$fecha_vencimiento", prestamo.FechaVencimiento.ToString("O"));
        command.Parameters.AddWithValue(
            "$fecha_devolucion",
            prestamo.FechaDevolucion.HasValue
                ? (object)prestamo.FechaDevolucion.Value.ToString("O")
                : DBNull.Value);
        command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());
    }

    private static Prestamo MapearPrestamo(SqliteDataReader reader)
    {
        DateTime? fechaDevolucion = reader.IsDBNull(3)
            ? null
            : DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

        return new Prestamo
        {
            Id = reader.GetInt32(0),
            FechaPrestamo = DateTime.Parse(reader.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            FechaVencimiento = DateTime.Parse(reader.GetString(2), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            FechaDevolucion = fechaDevolucion,
            Estado = Enum.Parse<EstadoPrestamo>(reader.GetString(4)),
            Libro = new Libro
            {
                Id = reader.GetInt32(5),
                Titulo = reader.GetString(6),
                Autor = reader.GetString(7),
                AnioPublicacion = reader.GetInt32(8),
                Disponible = reader.GetInt32(9) == 1,
                Isbn = reader.IsDBNull(10) ? "" : reader.GetString(10)
            },
            Usuario = new Usuario
            {
                Id = reader.GetInt32(11),
                Documento = reader.GetString(12),
                Nombre = reader.GetString(13),
                Contacto = reader.GetString(14),
                Activo = reader.GetInt32(15) == 1
            }
        };
    }
}