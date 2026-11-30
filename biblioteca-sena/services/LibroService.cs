using BibliotecaSena.Models;
using BibliotecaSena.Repositories;
namespace BibliotecaSena.Services;
public class LibroService
{
    private readonly ILibroRepository _repositorio;
    public LibroService(ILibroRepository repositorio) { _repositorio = repositorio; }
    private void Validar(Libro libro)
    {
        libro.Isbn = libro.Isbn.Trim();
        if (string.IsNullOrWhiteSpace(libro.Isbn) || string.IsNullOrWhiteSpace(libro.Titulo) || string.IsNullOrWhiteSpace(libro.Autor) || libro.AnioPublicacion <= 0)
            throw new ArgumentException("Complete los datos del libro y escriba un año positivo.");
    }
    public void AgregarLibro(Libro libro) { Validar(libro); libro.Disponible = true; libro.Id = checked((int)_repositorio.Crear(libro)); }
    public bool ActualizarLibro(Libro libro) { Validar(libro); return _repositorio.Actualizar(libro); }
    public bool EliminarLibro(int id) => _repositorio.Eliminar(id);
    public List<Libro> ObtenerTodos() => _repositorio.ObtenerTodos().ToList();
    public Libro? BuscarPorId(int id) => _repositorio.ObtenerPorId(id);
    public Libro? BuscarPorIsbn(string isbn) => ObtenerTodos().FirstOrDefault(l => l.Isbn == isbn.Trim());
    public List<Libro> BuscarPorTitulo(string titulo) => ObtenerTodos().Where(l => l.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase)).ToList();
    public List<Libro> BuscarPorAutor(string autor) => ObtenerTodos().Where(l => l.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase)).ToList();
    public List<Libro> OrdenarPorTitulo() => ObtenerTodos().OrderBy(l => l.Titulo).ToList();
    public List<Libro> OrdenarPorAnio() => ObtenerTodos().OrderBy(l => l.AnioPublicacion).ToList();
    public int TotalLibros() => _repositorio.Contar();
    public int LibrosDisponibles() => ObtenerTodos().Count(l => l.Disponible);
    public int LibrosPrestados() => ObtenerTodos().Count(l => !l.Disponible);
}
