using BibliotecaSena.Models;
using BibliotecaSena.Data;
using Microsoft.Data.Sqlite;
namespace BibliotecaSena.Repositories;
public class UsuarioRepository : IUsuarioRepository
{
    private readonly Database _database;
    public UsuarioRepository(Database database) { _database = database; }
    public long Crear(Usuario entidad)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO usuarios (documento, nombre, contacto, activo) VALUES ($documento, $nombre, $contacto, $activo) RETURNING id";
        command.Parameters.AddWithValue("$documento", entidad.Documento);
        command.Parameters.AddWithValue("$nombre", entidad.Nombre);
        command.Parameters.AddWithValue("$contacto", entidad.Contacto);
        command.Parameters.AddWithValue("$activo", entidad.Activo ? 1 : 0);
        return Convert.ToInt64(command.ExecuteScalar());
    }
    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, documento, nombre, contacto, activo FROM usuarios";
        using var reader = command.ExecuteReader();
        var resultado = new List<Usuario>();
        while (reader.Read()) resultado.Add(MapearUsuario(reader));
        return resultado;
    }
    public Usuario? ObtenerPorId(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, documento, nombre, contacto, activo FROM usuarios WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearUsuario(reader) : null;
    }
    public bool Actualizar(Usuario entidad)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE usuarios SET documento = $documento, nombre = $nombre, contacto = $contacto, activo = $activo WHERE id = $id";
        command.Parameters.AddWithValue("$id", entidad.Id);
        command.Parameters.AddWithValue("$documento", entidad.Documento);
        command.Parameters.AddWithValue("$nombre", entidad.Nombre);
        command.Parameters.AddWithValue("$contacto", entidad.Contacto);
        command.Parameters.AddWithValue("$activo", entidad.Activo ? 1 : 0);
        return command.ExecuteNonQuery() > 0;
    }
    public bool Eliminar(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM usuarios WHERE id = $id AND NOT EXISTS (SELECT 1 FROM prestamos WHERE usuario_id = $id)";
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
