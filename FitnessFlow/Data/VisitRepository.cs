using Microsoft.Data.Sqlite;
using FitnessFlow.Models;
using System;
using System.Collections.Generic;

namespace FitnessFlow.Data
{
    public class VisitRepository
    {
        public List<Visit> GetAll(DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            var list = new List<Visit>();
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            string sql = @"
                SELECT v.Id, v.ClientId, c.FullName, v.MembershipId, m.Name, v.VisitDate, v.ExpiryDate, v.IsValid
                FROM Visits v
                JOIN Clients c ON c.Id = v.ClientId
                JOIN Memberships m ON m.Id = v.MembershipId
                WHERE ( @dateFrom IS NULL OR v.VisitDate >= @dateFrom )
                  AND ( @dateTo IS NULL OR v.VisitDate <= @dateTo )
                ORDER BY v.VisitDate DESC";
            command.CommandText = sql;
            command.Parameters.AddWithValue("@dateFrom", dateFrom?.ToString("s") ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@dateTo", dateTo?.ToString("s") ?? (object)DBNull.Value);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Visit
                {
                    Id = reader.GetInt32(0),
                    ClientId = reader.GetInt32(1),
                    ClientName = reader.GetString(2),
                    MembershipId = reader.GetInt32(3),
                    MembershipName = reader.GetString(4),
                    VisitDate = DateTime.Parse(reader.GetString(5)),
                    ExpiryDate = reader.IsDBNull(6) ? null : DateTime.Parse(reader.GetString(6)),
                    IsValid = reader.GetInt32(7) == 1
                });
            }
            return list;
        }

        public void Add(Visit visit)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Visits (ClientId, MembershipId, VisitDate, ExpiryDate, IsValid)
                VALUES ($clientId, $membershipId, $visitDate, $expiryDate, $isValid)";
            command.Parameters.AddWithValue("$clientId", visit.ClientId);
            command.Parameters.AddWithValue("$membershipId", visit.MembershipId);
            command.Parameters.AddWithValue("$visitDate", visit.VisitDate.ToString("s"));
            command.Parameters.AddWithValue("$expiryDate", visit.ExpiryDate?.ToString("s") ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("$isValid", visit.IsValid ? 1 : 0);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Visits WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }
    }
}