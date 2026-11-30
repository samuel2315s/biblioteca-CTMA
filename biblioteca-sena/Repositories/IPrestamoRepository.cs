using BibliotecaSena.Models;
namespace BibliotecaSena.Repositories;
public interface IPrestamoRepository
{
    long Crear(Prestamo prestamo);
    IReadOnlyList<Prestamo> ObtenerTodos();
    Prestamo? ObtenerPorId(long id);
    bool Actualizar(Prestamo prestamo);
    bool Eliminar(long id);
    bool Devolver(long id);
    int ContarActivos();
}
