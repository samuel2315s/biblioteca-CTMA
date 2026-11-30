using BibliotecaSena.Models;
using BibliotecaSena.Data;
using Microsoft.Data.Sqlite;

namespace BibliotecaSena.Repositories;

public class LibroRepository : ILibroRepository
{
    private readonly Database _database;

    public LibroRepository(Database database)
    {
        _database = database;
    }

    public long Crear(Libro libro)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO libros
            (isbn, titulo, autor, anio, disponible)
            VALUES
            ($isbn, $titulo, $autor, $anio, $disponible)
            RETURNING id;
            """;

        command.Parameters.AddWithValue("$isbn", libro.Isbn);
        command.Parameters.AddWithValue("$titulo", libro.Titulo);
        command.Parameters.AddWithValue("$autor", libro.Autor);
        command.Parameters.AddWithValue("$anio", libro.AnioPublicacion);
        command.Parameters.AddWithValue(
            "$disponible", libro.Disponible ? 1 : 0);

        return Convert.ToInt64(command.ExecuteScalar());
    }

    public IReadOnlyList<Libro> ObtenerTodos()
    {
        List<Libro> libros = new List<Libro>();

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM libros";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            libros.Add(MapearLibro(reader));
        }

        return libros;
    }

    public Libro? ObtenerPorId(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            "SELECT * FROM libros WHERE id = $id";

        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return MapearLibro(reader);
        }

        return null;
    }

    public bool Actualizar(Libro libro)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            UPDATE libros SET
                isbn = $isbn,
                titulo = $titulo,
                autor = $autor,
                anio = $anio
            WHERE id = $id
            """;

        command.Parameters.AddWithValue("$id", libro.Id);
        command.Parameters.AddWithValue("$isbn", libro.Isbn);
        command.Parameters.AddWithValue("$titulo", libro.Titulo);
        command.Parameters.AddWithValue("$autor", libro.Autor);
        command.Parameters.AddWithValue("$anio", libro.AnioPublicacion);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            DELETE FROM libros
            WHERE id = $id AND disponible = 1
            AND NOT EXISTS (
                SELECT 1 FROM prestamos WHERE libro_id = $id
            )
            """;

        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public int Contar()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = "SELECT COUNT(*) FROM libros";

        return Convert.ToInt32(command.ExecuteScalar());
    }

    private Libro MapearLibro(SqliteDataReader reader)
    {
        return new Libro
        {
            Id = reader.GetInt32(0),
            Isbn = reader.GetString(1),
            Titulo = reader.GetString(2),
            Autor = reader.GetString(3),
            AnioPublicacion = reader.GetInt32(4),
            Disponible = reader.GetInt32(5) == 1
        };
    }
}