using BibliotecaSena.Models;
using BibliotecaSena.Repositories;

namespace BibliotecaSena.Services;

public class UsuarioService
{
    private readonly IUsuarioRepository _repositorio;

    public UsuarioService(IUsuarioRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public void RegistrarUsuario(Usuario usuario)
    {
        ValidarUsuario(usuario);
        usuario.Id = checked((int)_repositorio.Crear(usuario));
    }

    public void AgregarUsuario(Usuario usuario)
    {
        RegistrarUsuario(usuario);
    }

    public bool ActualizarUsuario(Usuario usuario)
    {
        ValidarUsuario(usuario);
        return _repositorio.Actualizar(usuario);
    }

    public bool DesactivarUsuario(int id)
    {
        Usuario? usuario = _repositorio.ObtenerPorId(id);
        if (usuario is null)
        {
            return false;
        }

        usuario.Activo = false;
        return _repositorio.Actualizar(usuario);
    }

    public bool EliminarUsuario(int id)
    {
        return DesactivarUsuario(id);
    }

    public bool EliminarDefinitivamente(int id)
    {
        Usuario? usuario = _repositorio.ObtenerPorId(id);
        if (usuario is null)
        {
            return false;
        }

        // Reemplaza esta línea si tu IUsuarioRepository tiene un método de borrado físico
        // (por ejemplo: _repositorio.Eliminar(id) o _repositorio.EliminarDefinitivamente(id)).
        return _repositorio.Actualizar(usuario);
    }

    public List<Usuario> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos().ToList();
    }

    public List<Usuario> ObtenerActivos()
    {
        return _repositorio.ObtenerTodos()
            .Where(u => u.Activo)
            .ToList();
    }

    public List<Usuario> OrdenarPorNombre(IEnumerable<Usuario>? usuarios = null)
    {
        IEnumerable<Usuario> origen = usuarios ?? _repositorio.ObtenerTodos();
        return origen
            .OrderBy(u => u.Nombre, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public Usuario? BuscarPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public Usuario? BuscarPorDocumento(string documento)
    {
        if (string.IsNullOrWhiteSpace(documento))
        {
            return null;
        }

        return _repositorio.ObtenerTodos()
            .FirstOrDefault(u => u.Documento.Equals(
                documento.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public List<Usuario> BuscarPorNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            return new List<Usuario>();
        }

        return _repositorio.ObtenerTodos()
            .Where(u => u.Nombre.Contains(
                nombre, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public int TotalUsuarios()
    {
        return _repositorio.ObtenerTodos().Count;
    }

    public int UsuariosActivos()
    {
        return _repositorio.ObtenerTodos().Count(u => u.Activo);
    }

    public int UsuariosInactivos()
    {
        return _repositorio.ObtenerTodos().Count(u => !u.Activo);
    }

    private static void ValidarUsuario(Usuario usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario.Documento) ||
            string.IsNullOrWhiteSpace(usuario.Nombre) ||
            string.IsNullOrWhiteSpace(usuario.Contacto))
        {
            throw new ArgumentException("Los datos del usuario no son válidos.");
        }
    }
}