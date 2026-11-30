namespace BibliotecaSena.Exceptions;
public class LibroNoDisponibleException : Exception
{
    public LibroNoDisponibleException(string mensaje) : base(mensaje) { }
}
