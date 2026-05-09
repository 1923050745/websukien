using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Websukien.Models;

namespace Websukien.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly string _connectionString;

    public UsersController(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    [HttpGet]
    public IActionResult GetAllUsers()
    {
        var users = new List<User>();

        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            try
            {
                conn.Open();
                string query = "SELECT id, full_name, email, phone, role, created_at FROM users";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                FullName = reader["full_name"].ToString() ?? "",
                                Email = reader["email"].ToString() ?? "",
                                Phone = reader["phone"]?.ToString(),
                                Role = reader["role"].ToString() ?? "attendee",
                                CreatedAt = Convert.ToDateTime(reader["created_at"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        return Ok(users);
    }

    [HttpPost("register")]
    public IActionResult RegisterUser([FromBody] User newUser)
    {
        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            try
            {
                conn.Open();
                // Check if email exists
                string checkQuery = "SELECT COUNT(1) FROM users WHERE email = @email";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@email", newUser.Email);
                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists > 0) return BadRequest("Email is already in use.");
                }

                string query = @"INSERT INTO users (full_name, email, password_hash, phone, role, created_at) 
                                 OUTPUT INSERTED.id 
                                 VALUES (@full_name, @email, @password_hash, @phone, @role, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@full_name", newUser.FullName);
                    cmd.Parameters.AddWithValue("@email", newUser.Email);
                    // SHOULD HASH PASSWORD IN REAL SCENARIO
                    cmd.Parameters.AddWithValue("@password_hash", newUser.PasswordHash); 
                    cmd.Parameters.AddWithValue("@phone", (object?)newUser.Phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@role", string.IsNullOrEmpty(newUser.Role) ? "attendee" : newUser.Role);

                    newUser.Id = (int)cmd.ExecuteScalar();
                    newUser.PasswordHash = "******"; // Hide password hash in response
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        return Ok(newUser);
    }
}
