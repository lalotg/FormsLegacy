using System.Data;
using Microsoft.Data.Sqlite;

namespace FormsLegacy;

public static class DB
{
    private static readonly string _connectionString = "Data Source=Alumnos.db";

    public static void ExecuteNonQuery(string sql, params SqliteParameter[]? parameters)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = new SqliteCommand(sql, connection);
        if (parameters != null)
            command.Parameters.AddRange(parameters);
        command.ExecuteNonQuery();
    }

    public static DataTable ExecuteQuery(string sql, params SqliteParameter[]? parameters)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = new SqliteCommand(sql, connection);
        if (parameters != null)
            command.Parameters.AddRange(parameters);
        using var reader = command.ExecuteReader();
        var dt = new DataTable();
        dt.Load(reader);
        return dt;
    }

    public static void InitializeDatabase()
    {
        CreateTables();
        SeedData();
    }

    private static void CreateTables()
    {
        ExecuteNonQuery("""
            CREATE TABLE IF NOT EXISTS Alumnos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Apellido TEXT NOT NULL,
                FechaNacimiento TEXT,
                Email TEXT
            )
            """);

        ExecuteNonQuery("""
            CREATE TABLE IF NOT EXISTS Materias (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Codigo TEXT NOT NULL,
                Descripcion TEXT
            )
            """);

        ExecuteNonQuery("""
            CREATE TABLE IF NOT EXISTS Calificaciones (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                AlumnoId INTEGER NOT NULL,
                MateriaId INTEGER NOT NULL,
                Nota REAL NOT NULL,
                Periodo INTEGER NOT NULL,
                Fecha TEXT,
                FOREIGN KEY (AlumnoId) REFERENCES Alumnos(Id),
                FOREIGN KEY (MateriaId) REFERENCES Materias(Id)
            )
            """);
    }

    private static void SeedData()
    {
        var count = (long)ExecuteQuery("SELECT COUNT(*) FROM Alumnos").Rows[0][0];
        if (count > 0)
            return;

        ExecuteNonQuery("INSERT INTO Alumnos (Nombre, Apellido, FechaNacimiento, Email) VALUES ('Juan', 'Pérez', '2000-05-15', 'juan.perez@email.com')");
        ExecuteNonQuery("INSERT INTO Alumnos (Nombre, Apellido, FechaNacimiento, Email) VALUES ('María', 'García', '2001-08-22', 'maria.garcia@email.com')");
        ExecuteNonQuery("INSERT INTO Alumnos (Nombre, Apellido, FechaNacimiento, Email) VALUES ('Carlos', 'López', '1999-12-03', 'carlos.lopez@email.com')");
        ExecuteNonQuery("INSERT INTO Alumnos (Nombre, Apellido, FechaNacimiento, Email) VALUES ('Ana', 'Martínez', '2002-03-10', 'ana.martinez@email.com')");
        ExecuteNonQuery("INSERT INTO Alumnos (Nombre, Apellido, FechaNacimiento, Email) VALUES ('Pedro', 'Sánchez', '2000-07-18', 'pedro.sanchez@email.com')");

        ExecuteNonQuery("INSERT INTO Materias (Nombre, Codigo, Descripcion) VALUES ('Matemáticas', 'MAT101', 'Matemáticas básicas')");
        ExecuteNonQuery("INSERT INTO Materias (Nombre, Codigo, Descripcion) VALUES ('Lengua', 'LEN101', 'Lengua y literatura')");
        ExecuteNonQuery("INSERT INTO Materias (Nombre, Codigo, Descripcion) VALUES ('Ciencias', 'CIE101', 'Ciencias naturales')");
        ExecuteNonQuery("INSERT INTO Materias (Nombre, Codigo, Descripcion) VALUES ('Historia', 'HIS101', 'Historia universal')");
        ExecuteNonQuery("INSERT INTO Materias (Nombre, Codigo, Descripcion) VALUES ('Inglés', 'ING101', 'Inglés básico')");

        string[] calificaciones = [
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (1, 1, 8.5, 1, '2025-03-15')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (1, 2, 7.0, 2, '2025-05-20')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (1, 3, 9.0, 3, '2025-08-10')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (1, 4, 6.5, 4, '2025-11-05')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (2, 1, 9.5, 1, '2025-03-18')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (2, 5, 8.0, 2, '2025-05-22')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (2, 2, 7.5, 3, '2025-08-12')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (2, 3, 9.0, 4, '2025-11-08')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (3, 4, 5.0, 1, '2025-03-20')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (3, 5, 6.0, 2, '2025-05-25')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (3, 1, 7.0, 3, '2025-08-15')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (3, 2, 4.5, 4, '2025-11-10')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (4, 3, 8.0, 1, '2025-03-22')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (4, 4, 9.0, 2, '2025-05-28')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (4, 5, 7.5, 3, '2025-08-18')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (4, 1, 8.5, 4, '2025-11-12')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (5, 2, 6.0, 1, '2025-03-25')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (5, 3, 5.5, 2, '2025-05-30')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (5, 4, 7.0, 3, '2025-08-20')",
            "INSERT INTO Calificaciones (AlumnoId, MateriaId, Nota, Periodo, Fecha) VALUES (5, 5, 6.5, 4, '2025-11-15')",
        ];

        foreach (var sql in calificaciones)
            ExecuteNonQuery(sql);
    }
}
