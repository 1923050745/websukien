using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Websukien.Models;

namespace Websukien.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EventsController : ControllerBase
{
    private readonly string _connectionString;

    public EventsController(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    [HttpGet]
    public IActionResult GetAllEvents([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? searchTerm = null, [FromQuery] string? status = null)
    {
        var events = new List<Event>();

        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;
        int offset = (page - 1) * pageSize;

        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            try
            {
                conn.Open();
                string query = @"SELECT id, organizer_id, category_id, title, description, location, start_time, end_time, banner_url, status, created_at, updated_at 
                                 FROM events 
                                 WHERE (@Status IS NULL OR status = @Status)
                                 AND (@SearchTerm IS NULL OR title LIKE '%' + @SearchTerm + '%')
                                 ORDER BY created_at DESC
                                 OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
                
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", (object?)status ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SearchTerm", (object?)searchTerm ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Offset", offset);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            events.Add(new Event
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                OrganizerId = Convert.ToInt32(reader["organizer_id"]),
                                CategoryId = Convert.ToInt32(reader["category_id"]),
                                Title = reader["title"].ToString() ?? "",
                                Description = reader["description"]?.ToString(),
                                Location = reader["location"].ToString() ?? "",
                                StartTime = Convert.ToDateTime(reader["start_time"]),
                                EndTime = Convert.ToDateTime(reader["end_time"]),
                                BannerUrl = reader["banner_url"]?.ToString(),
                                Status = reader["status"].ToString() ?? "draft",
                                CreatedAt = Convert.ToDateTime(reader["created_at"]),
                                UpdatedAt = Convert.ToDateTime(reader["updated_at"])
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

        return Ok(events);
    }

    [HttpGet("upcoming")]
    public IActionResult GetUpcomingEvents([FromQuery] int count = 5)
    {
        var events = new List<Event>();

        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            try
            {
                conn.Open();
                string query = @"SELECT TOP (@Count) id, organizer_id, category_id, title, description, location, start_time, end_time, banner_url, status, created_at, updated_at 
                                 FROM events 
                                 WHERE start_time > GETDATE() AND status = 'published'
                                 ORDER BY start_time ASC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Count", count);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            events.Add(new Event
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                OrganizerId = Convert.ToInt32(reader["organizer_id"]),
                                CategoryId = Convert.ToInt32(reader["category_id"]),
                                Title = reader["title"].ToString() ?? "",
                                Description = reader["description"]?.ToString(),
                                Location = reader["location"].ToString() ?? "",
                                StartTime = Convert.ToDateTime(reader["start_time"]),
                                EndTime = Convert.ToDateTime(reader["end_time"]),
                                BannerUrl = reader["banner_url"]?.ToString(),
                                Status = reader["status"].ToString() ?? "published",
                                CreatedAt = Convert.ToDateTime(reader["created_at"]),
                                UpdatedAt = Convert.ToDateTime(reader["updated_at"])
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

        return Ok(events);
    }

    [HttpGet("{id}")]
    public IActionResult GetEventById(int id)
    {
        Event? ev = null;

        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            try
            {
                conn.Open();
                string query = "SELECT id, organizer_id, category_id, title, description, location, start_time, end_time, banner_url, status, created_at, updated_at FROM events WHERE id = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ev = new Event
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                OrganizerId = Convert.ToInt32(reader["organizer_id"]),
                                CategoryId = Convert.ToInt32(reader["category_id"]),
                                Title = reader["title"].ToString() ?? "",
                                Description = reader["description"]?.ToString(),
                                Location = reader["location"].ToString() ?? "",
                                StartTime = Convert.ToDateTime(reader["start_time"]),
                                EndTime = Convert.ToDateTime(reader["end_time"]),
                                BannerUrl = reader["banner_url"]?.ToString(),
                                Status = reader["status"].ToString() ?? "draft",
                                CreatedAt = Convert.ToDateTime(reader["created_at"]),
                                UpdatedAt = Convert.ToDateTime(reader["updated_at"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        if (ev == null)
        {
            return NotFound("Event not found.");
        }

        return Ok(ev);
    }

    [HttpPost]
    public IActionResult CreateEvent([FromBody] Event newEvent)
    {
        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            try
            {
                conn.Open();
                string query = @"INSERT INTO events (organizer_id, category_id, title, description, location, start_time, end_time, banner_url, status, created_at, updated_at) 
                                 OUTPUT INSERTED.id 
                                 VALUES (@organizer_id, @category_id, @title, @description, @location, @start_time, @end_time, @banner_url, @status, GETDATE(), GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@organizer_id", newEvent.OrganizerId);
                    cmd.Parameters.AddWithValue("@category_id", newEvent.CategoryId);
                    cmd.Parameters.AddWithValue("@title", newEvent.Title);
                    cmd.Parameters.AddWithValue("@description", (object?)newEvent.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@location", newEvent.Location);
                    cmd.Parameters.AddWithValue("@start_time", newEvent.StartTime);
                    cmd.Parameters.AddWithValue("@end_time", newEvent.EndTime);
                    cmd.Parameters.AddWithValue("@banner_url", (object?)newEvent.BannerUrl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@status", newEvent.Status);

                    newEvent.Id = (int)cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        return CreatedAtAction(nameof(GetEventById), new { id = newEvent.Id }, newEvent);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateEvent(int id, [FromBody] Event updatedEvent)
    {
        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            try
            {
                conn.Open();
                string query = @"UPDATE events 
                                 SET organizer_id = @organizer_id, category_id = @category_id, title = @title, description = @description, 
                                     location = @location, start_time = @start_time, end_time = @end_time, banner_url = @banner_url, 
                                     status = @status, updated_at = GETDATE()
                                 WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@organizer_id", updatedEvent.OrganizerId);
                    cmd.Parameters.AddWithValue("@category_id", updatedEvent.CategoryId);
                    cmd.Parameters.AddWithValue("@title", updatedEvent.Title);
                    cmd.Parameters.AddWithValue("@description", (object?)updatedEvent.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@location", updatedEvent.Location);
                    cmd.Parameters.AddWithValue("@start_time", updatedEvent.StartTime);
                    cmd.Parameters.AddWithValue("@end_time", updatedEvent.EndTime);
                    cmd.Parameters.AddWithValue("@banner_url", (object?)updatedEvent.BannerUrl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@status", updatedEvent.Status);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected == 0)
                    {
                        return NotFound("Event not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteEvent(int id)
    {
        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            try
            {
                conn.Open();
                string query = "DELETE FROM events WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected == 0)
                    {
                        return NotFound("Event not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        return NoContent();
    }
}