using Dapper;
using Microsoft.Data.Sqlite;

namespace MauiAppInventario;

public class Productos
{
    private string cadenaConexion;

    public Productos()
    {
        string ruta = Path.Combine(
            FileSystem.AppDataDirectory,
            "inventario.db");

        cadenaConexion = "Data Source=" + ruta;

        using var connection = new SqliteConnection(cadenaConexion);

        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Productos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Precio REAL,
                Cantidad INTEGER
            )");
    }

    public void Create(Producto producto)
    {
        using var connection = new SqliteConnection(cadenaConexion);

        connection.Execute(
            @"INSERT INTO Productos (Nombre, Precio, Cantidad)
              VALUES (@Nombre, @Precio, @Cantidad)",
            producto);
    }

    public List<Producto> ReadAll()
    {
        using var connection = new SqliteConnection(cadenaConexion);

        return connection.Query<Producto>(
            "SELECT * FROM Productos").ToList();
    }

    public Producto? ReadById(int id)
    {
        using var connection = new SqliteConnection(cadenaConexion);

        return connection.QueryFirstOrDefault<Producto>(
            "SELECT * FROM Productos WHERE Id = @Id",
            new { Id = id });
    }

    public void Update(Producto producto)
    {
        using var connection = new SqliteConnection(cadenaConexion);

        connection.Execute(
            @"UPDATE Productos
              SET Nombre = @Nombre,
                  Precio = @Precio,
                  Cantidad = @Cantidad
              WHERE Id = @Id",
            producto);
    }

    public void Delete(int id)
    {
        using var connection = new SqliteConnection(cadenaConexion);

        connection.Execute(
            "DELETE FROM Productos WHERE Id = @Id",
            new { Id = id });
    }
}