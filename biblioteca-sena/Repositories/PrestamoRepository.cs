using BibliotecaSena.Models;
using BibliotecaSena.Data;
using BibliotecaSena.Exceptions;
using Microsoft.Data.Sqlite;
using System.Globalization;
namespace BibliotecaSena.Repositories;
public class PrestamoRepository : IPrestamoRepository
{
    private readonly Database _database;
    public PrestamoRepository(Database database) { _database = database; }
    private const string Consulta = """
        SELECT p.id,p.fecha_prestamo,p.fecha_limite,p.fecha_devolucion,p.estado,
        l.id,l.isbn,l.titulo,l.autor,l.anio,l.disponible,
        u.id,u.documento,u.nombre,u.contacto,u.activo
        FROM prestamos p JOIN libros l ON p.libro_id=l.id JOIN usuarios u ON p.usuario_id=u.id
        """;
    private static string Fecha(DateTime fecha) => fecha.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
    public long Crear(Prestamo prestamo)
    {
        using var connection = _database.GetConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            using var libro = connection.CreateCommand();
            libro.Transaction = transaction;
            libro.CommandText = "UPDATE libros SET disponible=0 WHERE id=$id AND disponible=1";
            libro.Parameters.AddWithValue("$id", prestamo.Libro.Id);
            if (libro.ExecuteNonQuery() != 1) throw new LibroNoDisponibleException("Libro no disponible.");
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO prestamos (libro_id,usuario_id,fecha_prestamo,fecha_limite,estado)
                SELECT $libro,$usuario,$inicio,$limite,$estado
                WHERE EXISTS (SELECT 1 FROM usuarios WHERE id=$usuario AND activo=1)
                RETURNING id
                """;
            command.Parameters.AddWithValue("$libro", prestamo.Libro.Id);
            command.Parameters.AddWithValue("$usuario", prestamo.Usuario.Id);
            command.Parameters.AddWithValue("$inicio", Fecha(prestamo.FechaPrestamo));
            command.Parameters.AddWithValue("$limite", Fecha(prestamo.FechaVencimiento));
            command.Parameters.AddWithValue("$estado", prestamo.EstaVencido() ? "Vencido" : "Activo");
            var resultado = command.ExecuteScalar();
            if (resultado == null) throw new InvalidOperationException("Usuario inexistente o inactivo.");
            long id = Convert.ToInt64(resultado);
            transaction.Commit();
            return id;
        }
        catch { transaction.Rollback(); throw; }
    }
    private void ActualizarEstados()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE prestamos SET estado=CASE WHEN julianday(fecha_limite)<julianday('now') THEN 'Vencido' ELSE 'Activo' END WHERE fecha_devolucion IS NULL";
        command.ExecuteNonQuery();
    }
    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        ActualizarEstados();
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = Consulta;
        using var reader = command.ExecuteReader();
        var resultado = new List<Prestamo>();
        while (reader.Read()) resultado.Add(MapearPrestamo(reader));
        return resultado;
    }
    public Prestamo? ObtenerPorId(long id)
    {
        ActualizarEstados();
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = Consulta + " WHERE p.id=$id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearPrestamo(reader) : null;
    }
    // Solo permite cambiar la fecha límite; la devolución tiene su propia transacción.
    public bool Actualizar(Prestamo prestamo)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE prestamos SET fecha_limite=$limite, estado=CASE WHEN julianday($limite)<julianday('now') THEN 'Vencido' ELSE 'Activo' END WHERE id=$id AND fecha_devolucion IS NULL";
        command.Parameters.AddWithValue("$limite", Fecha(prestamo.FechaVencimiento));
        command.Parameters.AddWithValue("$id", prestamo.Id);
        return command.ExecuteNonQuery() > 0;
    }
    public bool Devolver(long id)
    {
        using var connection = _database.GetConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "UPDATE prestamos SET estado='Devuelto',fecha_devolucion=$fecha WHERE id=$id AND fecha_devolucion IS NULL RETURNING libro_id";
            command.Parameters.AddWithValue("$fecha", Fecha(DateTime.Now));
            command.Parameters.AddWithValue("$id", id);
            var libroId = command.ExecuteScalar();
            if (libroId == null) { transaction.Rollback(); return false; }
            using var libro = connection.CreateCommand();
            libro.Transaction = transaction;
            libro.CommandText = "UPDATE libros SET disponible=1 WHERE id=$id AND disponible=0";
            libro.Parameters.AddWithValue("$id", libroId);
            if (libro.ExecuteNonQuery() != 1) throw new InvalidOperationException("No se pudo liberar el libro.");
            transaction.Commit();
            return true;
        }
        catch { transaction.Rollback(); throw; }
    }
    public bool Eliminar(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM prestamos WHERE id=$id AND estado='Devuelto'";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }
    public int ContarActivos()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM prestamos WHERE fecha_devolucion IS NULL AND julianday(fecha_limite)>=julianday('now')";
        return Convert.ToInt32(command.ExecuteScalar());
    }
    private Prestamo MapearPrestamo(SqliteDataReader r)
    {
        return new Prestamo
        {
            Id=r.GetInt32(0), FechaPrestamo=DateTime.Parse(r.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToLocalTime(),
            FechaVencimiento=DateTime.Parse(r.GetString(2), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToLocalTime(),
            FechaDevolucion=r.IsDBNull(3) ? null : DateTime.Parse(r.GetString(3), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToLocalTime(),
            Estado=Enum.Parse<EstadoPrestamo>(r.GetString(4)),
            Libro=new Libro { Id=r.GetInt32(5), Isbn=r.GetString(6), Titulo=r.GetString(7), Autor=r.GetString(8), AnioPublicacion=r.GetInt32(9), Disponible=r.GetInt32(10)==1 },
            Usuario=new Usuario { Id=r.GetInt32(11), Documento=r.GetString(12), Nombre=r.GetString(13), Contacto=r.GetString(14), Activo=r.GetInt32(15)==1 }
        };
    }
}
