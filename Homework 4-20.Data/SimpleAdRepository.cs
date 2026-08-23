using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework_4_20.Data
{
    public class SimpleAdRepository
    {
        private readonly string _connectionString;

        public SimpleAdRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void AddSimpleAd(SimpleAd ad)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO SimpleAds (Title, PhoneNumber, Description, DateCreated, UserId)
                                VALUES (@title, @phone, @description, GETDATE(), @userId)
                                SELECT SCOPE_IDeNTITY()";
            cmd.Parameters.AddWithValue("@title", ad.Title);
            cmd.Parameters.AddWithValue("@phone", ad.PhoneNumber);
            cmd.Parameters.AddWithValue("@description", ad.Description);
            cmd.Parameters.AddWithValue("@userId", ad.UserId);
            conn.Open();
            ad.Id = (int)(decimal)cmd.ExecuteScalar();
        }

        public List<SimpleAd> GetAllAds()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT sa.*, u.Name FROM SimpleAds sa
                                JOIN Users u ON sa.UserId = u.Id
                                ORDER BY sa.DateCreated DESC";
            conn.Open();
            var ads = new List<SimpleAd>();
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ads.Add(new SimpleAd
                {
                    Id = reader.Get<int>("Id"),
                    Title = reader.Get<string>("Title"),
                    PhoneNumber = reader.Get<string>("PhoneNumber"),
                    Description = reader.Get<string>("Description"),
                    DateCreated = reader.Get<DateTime>("DateCreated"),
                    UserId = reader.Get<int>("UserId"),
                    UserName = reader.Get<string>("Name")
                });
            }
            return ads;
        }

        public List<SimpleAd> GetAdsForUser(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT sa.*, u.Name FROM SimpleAds sa
                                JOIN Users u ON sa.UserId = u.Id
                                WHERE sa.UserId = @userId
                                ORDER BY sa.DateCreated DESC";
            cmd.Parameters.AddWithValue("@userId", userId);
            conn.Open();
            var ads = new List<SimpleAd>();
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ads.Add(new SimpleAd
                {
                    Id = reader.Get<int>("Id"),
                    Title = reader.Get<string>("Title"),
                    PhoneNumber = reader.Get<string>("PhoneNumber"),
                    Description = reader.Get<string>("Description"),
                    DateCreated = reader.Get<DateTime>("DateCreated"),
                    UserId = reader.Get<int>("UserId"),
                    UserName = reader.Get<string>("Name")
                });
            }
            return ads;
        }

        public int GetUserIdForAd(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT a.UserId FROM SimpleAds a WHERE a.Id = @id";
            cmd.Parameters.AddWithValue("id", id);
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public void DeleteAd(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM SimpleAds WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
