using System;
using System.Security.Cryptography;
using System.Text;
using System.Data.SQLite;
using WebApplicationAPIDemo.Model;
using WebApplicationAPIDemo.Persistence;

namespace WebApplicationAPIDemo.DAL.Service
{
    public class AuthService
    {
        // Hasheo SHA256 simple y efectivo
        public string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        public User Register(string username, string password)
        {
            string hash = HashPassword(password);

            using (var ctx = DbContext.GetInstance())
            {
                string query = "INSERT INTO Users (username, password_hash) VALUES (@u, @p)";
                using (var cmd = new SQLiteCommand(query, ctx))
                {
                    cmd.Parameters.Add(new SQLiteParameter("@u", username));
                    cmd.Parameters.Add(new SQLiteParameter("@p", hash));
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "SELECT last_insert_rowid()";
                    int id = Convert.ToInt32(cmd.ExecuteScalar());
                    return new User { Id = id, Username = username };
                }
            }
        }

        public User Login(string username, string password)
        {
            string hash = HashPassword(password);

            using (var ctx = DbContext.GetInstance())
            {
                string query = "SELECT * FROM Users WHERE username = @u AND password_hash = @p";
                using (var cmd = new SQLiteCommand(query, ctx))
                {
                    cmd.Parameters.Add(new SQLiteParameter("@u", username));
                    cmd.Parameters.Add(new SQLiteParameter("@p", hash));

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Username = reader["username"].ToString(),
                                CreatedAt = Convert.ToDateTime(reader["created_at"])
                            };
                        }
                    }
                }
            }
            return null; // Login fallido
        }
    }
}