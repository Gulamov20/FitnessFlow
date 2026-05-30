using Microsoft.Data.Sqlite;
using FitnessFlow.Services;
using System;

namespace FitnessFlow.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS Roles (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE
                );

                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Login TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    PasswordSalt TEXT NOT NULL,
                    FullName TEXT NOT NULL,
                    RoleId INTEGER NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1,
                    CreatedAt TEXT NOT NULL,
                    FOREIGN KEY (RoleId) REFERENCES Roles(Id)
                );

                CREATE TABLE IF NOT EXISTS LoginAttempts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserLogin TEXT NOT NULL,
                    IsSuccess INTEGER NOT NULL,
                    Message TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Clients (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Phone TEXT NOT NULL,
                    Email TEXT NOT NULL,
                    RegistrationDate TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS Memberships (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    DurationDays INTEGER NOT NULL,
                    Price REAL NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS Visits (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ClientId INTEGER NOT NULL,
                    MembershipId INTEGER NOT NULL,
                    VisitDate TEXT NOT NULL,
                    ExpiryDate TEXT,
                    IsValid INTEGER NOT NULL,
                    FOREIGN KEY (ClientId) REFERENCES Clients(Id),
                    FOREIGN KEY (MembershipId) REFERENCES Memberships(Id)
                );
            ");

            Execute(connection, @"
                INSERT OR IGNORE INTO Roles (Id, Name) VALUES 
                    (1, 'admin'),
                    (2, 'operator'),
                    (3, 'user');
            ");

            CreateAdminIfNotExists(connection);
        }

        private static void CreateAdminIfNotExists(SqliteConnection connection)
        {
            using var checkCmd = connection.CreateCommand();
            checkCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Login = 'admin'";
            long count = (long)checkCmd.ExecuteScalar();
            if (count > 0) return; 
            string salt = PasswordHasher.GenerateSalt();
            string hash = PasswordHasher.HashPassword("FitnessFlow2025!", salt);

            using var insertCmd = connection.CreateCommand();
            insertCmd.CommandText = @"
                INSERT INTO Users (Login, PasswordHash, PasswordSalt, FullName, RoleId, IsActive, CreatedAt)
                VALUES ($login, $hash, $salt, $fullName, $roleId, 1, $createdAt)";
            insertCmd.Parameters.AddWithValue("$login", "admin");
            insertCmd.Parameters.AddWithValue("$hash", hash);
            insertCmd.Parameters.AddWithValue("$salt", salt);
            insertCmd.Parameters.AddWithValue("$fullName", "Администратор системы");
            insertCmd.Parameters.AddWithValue("$roleId", 1);
            insertCmd.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("s"));
            insertCmd.ExecuteNonQuery();
        }

        private static void Execute(SqliteConnection connection, string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }
}