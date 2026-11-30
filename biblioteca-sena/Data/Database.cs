using Microsoft.Data.Sqlite;

namespace BibliotecaSena.Data;

public class Database
{
    private readonly string _connectionString;

    public Database()
    {
        string carpeta = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "BibliotecaCTMA"
        );

        Directory.CreateDirectory(carpeta);

        string ruta = Path.Combine(carpeta, "biblioteca.db");

        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = ruta,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true
        };

        _connectionString = builder.ToString();
    }

    public SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(_connectionString);

        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }
}