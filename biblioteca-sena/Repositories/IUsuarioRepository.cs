using BibliotecaSena.Models;
namespace BibliotecaSena.Repositories;
public interface IUsuarioRepository
{
    long Crear(Usuario entidad);
    IReadOnlyList<Usuario> ObtenerTodos();
    Usuario? ObtenerPorId(long id);
    bool Actualizar(Usuario entidad);
    bool Eliminar(long id);
}
