using BibliotecaSena.Models;
namespace BibliotecaSena.Repositories;
public interface ILibroRepository
{
    long Crear(Libro entidad);
    IReadOnlyList<Libro> ObtenerTodos();
    Libro? ObtenerPorId(long id);
    bool Actualizar(Libro entidad);
    bool Eliminar(long id);
    int Contar();
}
