using Microsoft.Data.Sqlite;
using FitnessFlow.Models;
using System.Collections.Generic;

namespace FitnessFlow.Data
{
    public class MembershipRepository
    {
        public List<Membership> GetAll(bool onlyActive = true)
        {
            var list = new List<Membership>();
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = onlyActive ?
                "SELECT Id, Name, DurationDays, Price, IsActive FROM Memberships WHERE IsActive = 1 ORDER BY Price" :
                "SELECT Id, Name, DurationDays, Price, IsActive FROM Memberships ORDER BY Name";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Membership
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    DurationDays = reader.GetInt32(2),
                    Price = reader.GetDecimal(3),
                    IsActive = reader.GetInt32(4) == 1
                });
            }
            return list;
        }

        public Membership? GetById(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, DurationDays, Price, IsActive FROM Memberships WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;
            return new Membership
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                DurationDays = reader.GetInt32(2),
                Price = reader.GetDecimal(3),
                IsActive = reader.GetInt32(4) == 1
            };
        }

        public void Add(Membership membership)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Memberships (Name, DurationDays, Price, IsActive)
                VALUES ($name, $days, $price, $isActive)";
            command.Parameters.AddWithValue("$name", membership.Name);
            command.Parameters.AddWithValue("$days", membership.DurationDays);
            command.Parameters.AddWithValue("$price", membership.Price);
            command.Parameters.AddWithValue("$isActive", membership.IsActive ? 1 : 0);
            command.ExecuteNonQuery();
        }

        public void Update(Membership membership)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Memberships SET Name=$name, DurationDays=$days, Price=$price, IsActive=$isActive
                WHERE Id=$id";
            command.Parameters.AddWithValue("$id", membership.Id);
            command.Parameters.AddWithValue("$name", membership.Name);
            command.Parameters.AddWithValue("$days", membership.DurationDays);
            command.Parameters.AddWithValue("$price", membership.Price);
            command.Parameters.AddWithValue("$isActive", membership.IsActive ? 1 : 0);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Memberships WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        public List<Membership> Search(string searchText)
        {
            var list = new List<Membership>();
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                command.CommandText = "SELECT Id, Name, DurationDays, Price, IsActive FROM Memberships ORDER BY Name";
            }
            else
            {
                command.CommandText = "SELECT Id, Name, DurationDays, Price, IsActive FROM Memberships WHERE Name LIKE @search ORDER BY Name";
                command.Parameters.AddWithValue("@search", "%" + searchText + "%");
            }
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Membership
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    DurationDays = reader.GetInt32(2),
                    Price = reader.GetDecimal(3),
                    IsActive = reader.GetInt32(4) == 1
                });
            }
            return list;
        }
    }
}