using BibliotecaSena.Models;
using BibliotecaSena.Repositories;

namespace BibliotecaSena.Services;

public class PrestamoService
{
    private readonly IPrestamoRepository _prestamoRepositorio;
    private readonly ILibroRepository? _libroRepositorio;
    private readonly IUsuarioRepository? _usuarioRepositorio;

    public PrestamoService(
        IPrestamoRepository prestamoRepositorio,
        ILibroRepository? libroRepositorio = null,
        IUsuarioRepository? usuarioRepositorio = null)
    {
        _prestamoRepositorio = prestamoRepositorio;
        _libroRepositorio = libroRepositorio;
        _usuarioRepositorio = usuarioRepositorio;
    }

    public Prestamo RegistrarPrestamo(
        Libro libro,
        Usuario usuario,
        DateTime fechaPrestamo,
        DateTime fechaVencimiento)
    {
        ArgumentNullException.ThrowIfNull(libro);
        ArgumentNullException.ThrowIfNull(usuario);

        if (fechaVencimiento < fechaPrestamo)
        {
            throw new ArgumentException(
                "La fecha de vencimiento no puede ser anterior a la fecha de préstamo.");
        }

        Libro libroActual = _libroRepositorio?.ObtenerPorId(libro.Id) ?? libro;
        Usuario usuarioActual = _usuarioRepositorio?.ObtenerPorId(usuario.Id) ?? usuario;

        if (!libroActual.Disponible)
        {
            throw new InvalidOperationException("El libro no está disponible para préstamo.");
        }

        if (!usuarioActual.Activo)
        {
            throw new InvalidOperationException("El usuario no está activo.");
        }

        var prestamo = new Prestamo(
            id: 0,
            libro: libroActual,
            usuario: usuarioActual,
            fechaPrestamo: fechaPrestamo,
            fechaVencimiento: fechaVencimiento)
        {
            Estado = DateTime.Now > fechaVencimiento
                ? EstadoPrestamo.Vencido
                : EstadoPrestamo.Activo
        };

        prestamo.Id = checked((int)_prestamoRepositorio.Crear(prestamo));

        if (_libroRepositorio is not null && libroActual.Id > 0)
        {
            libroActual.Disponible = false;
            _libroRepositorio.Actualizar(libroActual);
        }

        return prestamo;
    }

    public bool RegistrarDevolucion(int prestamoId, DateTime? fechaDevolucion = null)
    {
        Prestamo? prestamo = _prestamoRepositorio.ObtenerPorId(prestamoId);
        if (prestamo is null || prestamo.FechaDevolucion.HasValue)
        {
            return false;
        }

        DateTime fechaReal = fechaDevolucion ?? DateTime.Now;
        prestamo.FechaDevolucion = fechaReal;
        prestamo.Estado = fechaReal > prestamo.FechaVencimiento
            ? EstadoPrestamo.Devuelto
            : EstadoPrestamo.Devuelto;

        bool actualizado = _prestamoRepositorio.Actualizar(prestamo);

        if (actualizado && _libroRepositorio is not null && prestamo.Libro.Id > 0)
        {
            Libro? libro = _libroRepositorio.ObtenerPorId(prestamo.Libro.Id);
            if (libro is not null)
            {
                libro.Disponible = true;
                _libroRepositorio.Actualizar(libro);
            }
        }

        return actualizado;
    }

    public bool ActualizarEstado(int prestamoId, EstadoPrestamo nuevoEstado)
    {
        Prestamo? prestamo = _prestamoRepositorio.ObtenerPorId(prestamoId);
        if (prestamo is null)
        {
            return false;
        }

        prestamo.Estado = nuevoEstado;
        return _prestamoRepositorio.Actualizar(prestamo);
    }

    public List<Prestamo> ObtenerTodos()
    {
        return _prestamoRepositorio.ObtenerTodos()
            .Select(SincronizarEstado)
            .ToList();
    }

    public Prestamo? BuscarPorId(int id)
    {
        Prestamo? prestamo = _prestamoRepositorio.ObtenerPorId(id);
        return prestamo is null ? null : SincronizarEstado(prestamo);
    }

    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
    {
        return ObtenerTodos()
            .Where(p => p.Estado == estado)
            .ToList();
    }

    public List<Prestamo> BuscarPorUsuario(int usuarioId)
    {
        return ObtenerTodos()
            .Where(p => p.Usuario.Id == usuarioId)
            .ToList();
    }

    public List<Prestamo> BuscarPorLibro(int libroId)
    {
        return ObtenerTodos()
            .Where(p => p.Libro.Id == libroId)
            .ToList();
    }

    public List<Prestamo> ObtenerVencidos()
    {
        return ObtenerTodos()
            .Where(p => p.EstaVencido() || p.Estado == EstadoPrestamo.Vencido)
            .ToList();
    }

    public List<Prestamo> OrdenarPorFechaPrestamo()
    {
        return ObtenerTodos()
            .OrderByDescending(p => p.FechaPrestamo)
            .ToList();
    }

    public List<Prestamo> OrdenarPorFechaVencimiento()
    {
        return ObtenerTodos()
            .OrderBy(p => p.FechaVencimiento)
            .ToList();
    }

    public int TotalPrestamos()
    {
        return _prestamoRepositorio.ObtenerTodos().Count;
    }

    public int PrestamosActivos()
    {
        return _prestamoRepositorio.ContarActivos();
    }

    public int PrestamosVencidos()
    {
        return ObtenerVencidos().Count;
    }

    private Prestamo SincronizarEstado(Prestamo prestamo)
    {
        if (!prestamo.FechaDevolucion.HasValue &&
            prestamo.EstaVencido() &&
            prestamo.Estado != EstadoPrestamo.Vencido)
        {
            prestamo.Estado = EstadoPrestamo.Vencido;
            _prestamoRepositorio.Actualizar(prestamo);
        }

        return prestamo;
    }
}