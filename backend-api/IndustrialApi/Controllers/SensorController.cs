using Microsoft.AspNetCore.Mvc;
using Dapper;
using MySql.Data.MySqlClient;

namespace IndustrialApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SensorController : ControllerBase
{
    private readonly string? _connectionString;

    public SensorController(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection");
    }

    // Endpoint untuk mengambil 20 data terakhir (untuk grafik)
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        using var conn = new MySqlConnection(_connectionString);
        var sql = "SELECT * FROM sensor_logs ORDER BY created_at DESC LIMIT 20";
        var data = await conn.QueryAsync(sql);
        return Ok(data);
    }

    // Endpoint untuk status mesin saat ini (Real-time card)
    [HttpGet("latest")]
    public async Task<IActionResult> GetLatest()
    {
        using var conn = new MySqlConnection(_connectionString);
        var sql = "SELECT * FROM sensor_logs ORDER BY created_at DESC LIMIT 1";
        var data = await conn.QueryFirstOrDefaultAsync(sql);
        return Ok(data);
    }
}