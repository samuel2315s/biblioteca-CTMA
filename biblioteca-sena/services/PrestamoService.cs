using BibliotecaSena.Models;
using BibliotecaSena.Repositories;
using BibliotecaSena.Exceptions;
namespace BibliotecaSena.Services;
public class PrestamoService
{
    private readonly IPrestamoRepository _repositorio;
    public PrestamoService(IPrestamoRepository repositorio) { _repositorio = repositorio; }
    public bool AgregarPrestamo(Prestamo prestamo)
    {
        if (!prestamo.Libro.Disponible) throw new LibroNoDisponibleException("Libro no disponible.");
        if (!prestamo.Usuario.Activo) throw new InvalidOperationException("Usuario inactivo.");
        if (prestamo.FechaVencimiento < prestamo.FechaPrestamo) throw new ArgumentException("Fecha límite inválida.");
        prestamo.Id = checked((int)_repositorio.Crear(prestamo));
        return true;
    }
    public bool ActualizarPrestamo(Prestamo prestamo)
    {
        if (prestamo.FechaVencimiento < prestamo.FechaPrestamo) throw new ArgumentException("Fecha límite inválida.");
        return _repositorio.Actualizar(prestamo);
    }
    public bool EliminarPrestamo(int id) => _repositorio.Eliminar(id);
    public List<Prestamo> ObtenerTodos() => _repositorio.ObtenerTodos().ToList();
    public Prestamo? BuscarPorId(int id) => _repositorio.ObtenerPorId(id);
    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado) => ObtenerTodos().Where(p => p.Estado == estado).ToList();
    public List<Prestamo> OrdenarPorFechaLimite() => ObtenerTodos().OrderBy(p => p.FechaVencimiento).ToList();
    public bool DevolverPrestamo(int id) => _repositorio.Devolver(id);
    public int TotalPrestamos() => ObtenerTodos().Count;
    public int PrestamosActivos() => _repositorio.ContarActivos();
    public int PrestamosVencidos() => ObtenerTodos().Count(p => p.Estado == EstadoPrestamo.Vencido);
    public int PrestamosDevueltos() => ObtenerTodos().Count(p => p.Estado == EstadoPrestamo.Devuelto);
    public double PromedioDiasPrestamo() => ObtenerTodos().Select(p => p.DiasTranscurridos()).DefaultIfEmpty(0).Average();
}
