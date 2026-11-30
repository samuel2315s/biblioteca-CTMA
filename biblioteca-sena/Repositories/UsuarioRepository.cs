using BibliotecaSena.Models;
using Microsoft.Data.Sqlite;

namespace BibliotecaSena.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly string _connectionString;

    public UsuarioRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public long Crear(Usuario usuario)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO usuarios (documento, nombre, contacto, activo)
            VALUES ($documento, $nombre, $contacto, $activo)
            RETURNING id;
            """;

        command.Parameters.AddWithValue("$documento", usuario.Documento);
        command.Parameters.AddWithValue("$nombre", usuario.Nombre);
        command.Parameters.AddWithValue("$contacto", usuario.Contacto);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

        var result = command.ExecuteScalar();
        return result is long id ? id : Convert.ToInt64(result);
    }

    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        var usuarios = new List<Usuario>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, documento, nombre, contacto, activo FROM usuarios;";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            usuarios.Add(MapearUsuario(reader));
        }

        return usuarios;
    }

    public Usuario? ObtenerPorId(long id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, documento, nombre, contacto, activo
            FROM usuarios
            WHERE id = $id;
            """;

        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearUsuario(reader) : null;
    }

    public bool Actualizar(Usuario usuario)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE usuarios
            SET documento = $documento,
                nombre = $nombre,
                contacto = $contacto,
                activo = $activo
            WHERE id = $id;
            """;

        command.Parameters.AddWithValue("$id", usuario.Id);
        command.Parameters.AddWithValue("$documento", usuario.Documento);
        command.Parameters.AddWithValue("$nombre", usuario.Nombre);
        command.Parameters.AddWithValue("$contacto", usuario.Contacto);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(long id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM usuarios WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    private Usuario MapearUsuario(SqliteDataReader reader)
    {
        return new Usuario
        {
            Id = reader.GetInt32(0),
            Documento = reader.GetString(1),
            Nombre = reader.GetString(2),
            Contacto = reader.GetString(3),
            Activo = reader.GetInt32(4) == 1
        };
    }
}