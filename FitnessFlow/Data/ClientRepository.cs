using Microsoft.Data.Sqlite;
using FitnessFlow.Models;
using System;
using System.Collections.Generic;

namespace FitnessFlow.Data
{
    public class ClientRepository
    {
        public List<Client> GetAll(string search = "")
        {
            var list = new List<Client>();
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, FullName, Phone, Email, RegistrationDate, IsActive
                FROM Clients
                WHERE @search = '' OR FullName LIKE '%' || @search || '%' OR Phone LIKE '%' || @search || '%'
                ORDER BY FullName";
            command.Parameters.AddWithValue("@search", search);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Client
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Email = reader.GetString(3),
                    RegistrationDate = DateTime.Parse(reader.GetString(4)),
                    IsActive = reader.GetInt32(5) == 1
                });
            }
            return list;
        }

        public Client? GetById(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, FullName, Phone, Email, RegistrationDate, IsActive FROM Clients WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;
            return new Client
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Phone = reader.GetString(2),
                Email = reader.GetString(3),
                RegistrationDate = DateTime.Parse(reader.GetString(4)),
                IsActive = reader.GetInt32(5) == 1
            };
        }

        public void Add(Client client)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Clients (FullName, Phone, Email, RegistrationDate, IsActive)
                VALUES ($fullName, $phone, $email, $regDate, $isActive)";
            command.Parameters.AddWithValue("$fullName", client.FullName);
            command.Parameters.AddWithValue("$phone", client.Phone);
            command.Parameters.AddWithValue("$email", client.Email);
            command.Parameters.AddWithValue("$regDate", client.RegistrationDate.ToString("s"));
            command.Parameters.AddWithValue("$isActive", client.IsActive ? 1 : 0);
            command.ExecuteNonQuery();
        }

        public void Update(Client client)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Clients SET FullName=$fullName, Phone=$phone, Email=$email, RegistrationDate=$regDate, IsActive=$isActive
                WHERE Id=$id";
            command.Parameters.AddWithValue("$id", client.Id);
            command.Parameters.AddWithValue("$fullName", client.FullName);
            command.Parameters.AddWithValue("$phone", client.Phone);
            command.Parameters.AddWithValue("$email", client.Email);
            command.Parameters.AddWithValue("$regDate", client.RegistrationDate.ToString("s"));
            command.Parameters.AddWithValue("$isActive", client.IsActive ? 1 : 0);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Clients WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }
    }
}