using System.Data;
using System.Data.SQLite;

namespace ClinicManagement.Data;

public static class DatabaseHelper
{
    private static readonly string DbPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ClinicManagement", "clinic.db");

    public static string ConnectionString => $"Data Source={DbPath};Version=3;";

    public static void Initialize()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);

        using var conn = new SQLiteConnection(ConnectionString);
        conn.Open();

        // ── Create tables ────────────────────────────────────────────────────
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username     TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    Role         TEXT NOT NULL DEFAULT 'Staff'
                );
                CREATE TABLE IF NOT EXISTS Patients (
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name   TEXT    NOT NULL,
                    Age    INTEGER NOT NULL,
                    Gender TEXT    NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Doctors (
                    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name           TEXT NOT NULL,
                    Specialization TEXT NOT NULL,
                    Gender         TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Appointments (
                    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    PatientId       INTEGER NOT NULL,
                    DoctorId        INTEGER NOT NULL,
                    AppointmentDate TEXT    NOT NULL,
                    FOREIGN KEY(PatientId) REFERENCES Patients(Id),
                    FOREIGN KEY(DoctorId)  REFERENCES Doctors(Id)
                );
                CREATE TABLE IF NOT EXISTS Medicines (
                    Id   INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE
                );
                CREATE TABLE IF NOT EXISTS Bills (
                    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    PatientId       INTEGER NOT NULL,
                    MedicineId      INTEGER NOT NULL,
                    PaidAmount      REAL    NOT NULL DEFAULT 0,
                    TotalBillAmount REAL    NOT NULL DEFAULT 0,
                    BillDate        TEXT    NOT NULL,
                    FOREIGN KEY(PatientId)  REFERENCES Patients(Id),
                    FOREIGN KEY(MedicineId) REFERENCES Medicines(Id)
                );
                CREATE TABLE IF NOT EXISTS Prescriptions (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    PatientId   INTEGER NOT NULL,
                    DoctorId    INTEGER NOT NULL,
                    MedicineId  INTEGER NOT NULL,
                    Dose        TEXT    NOT NULL,
                    Frequency   TEXT    NOT NULL,
                    Duration    TEXT    NOT NULL,
                    PrescDate   TEXT    NOT NULL,
                    FOREIGN KEY(PatientId)  REFERENCES Patients(Id),
                    FOREIGN KEY(DoctorId)   REFERENCES Doctors(Id),
                    FOREIGN KEY(MedicineId) REFERENCES Medicines(Id)
                );";
            cmd.ExecuteNonQuery();
        }

        // ── Migration: add Role column if missing (existing databases) ───────
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "ALTER TABLE Users ADD COLUMN Role TEXT NOT NULL DEFAULT 'Staff'";
            cmd.ExecuteNonQuery();
        }
        catch { /* column already exists – safe to ignore */ }

        // ── Migration: add TotalBillAmount column if missing ─────────────────
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "ALTER TABLE Bills ADD COLUMN TotalBillAmount REAL NOT NULL DEFAULT 0";
            cmd.ExecuteNonQuery();
        }
        catch { /* column already exists – safe to ignore */ }

        // ── Seed default admin (use a fresh command with its own parameters) ─
        long userCount;
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = @u";
            cmd.Parameters.AddWithValue("@u", "admin");
            userCount = (long)(cmd.ExecuteScalar() ?? 0L);
        }

        if (userCount == 0)
        {
            // Hash FIRST, then insert — never share cmd objects across operations
            string hash = BCrypt.Net.BCrypt.HashPassword("admin123");
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Users (Username, PasswordHash, Role) VALUES ('admin', @h, 'Admin')";
            cmd.Parameters.AddWithValue("@h", hash);
            cmd.ExecuteNonQuery();
        }

        // ── Seed sample medicines ─────────────────────────────────────────────
        string[] medicines = { "Paracetamol", "Amoxicillin", "Ibuprofen", "Omeprazole", "Metformin" };
        foreach (var med in medicines)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT OR IGNORE INTO Medicines (Name) VALUES (@n)";
            cmd.Parameters.AddWithValue("@n", med);
            cmd.ExecuteNonQuery();
        }
    }

    // ── Public helpers ────────────────────────────────────────────────────────

    public static DataTable ExecuteQuery(string sql, params SQLiteParameter[] prms)
    {
        using var conn = new SQLiteConnection(ConnectionString);
        conn.Open();
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.Parameters.AddRange(prms);
        var dt = new DataTable();
        new SQLiteDataAdapter(cmd).Fill(dt);
        return dt;
    }

    public static int ExecuteNonQuery(string sql, params SQLiteParameter[] prms)
    {
        using var conn = new SQLiteConnection(ConnectionString);
        conn.Open();
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.Parameters.AddRange(prms);
        return cmd.ExecuteNonQuery();
    }

    public static object? ExecuteScalar(string sql, params SQLiteParameter[] prms)
    {
        using var conn = new SQLiteConnection(ConnectionString);
        conn.Open();
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.Parameters.AddRange(prms);
        return cmd.ExecuteScalar();
    }
}
