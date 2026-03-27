using System.Text;
using System.Text.Json;
using Dapper;
using MySql.Data.MySqlClient;
using MQTTnet;

namespace IndustrialApi;

public class MqttWorker : BackgroundService
{
    private readonly IConfiguration _config;
    private readonly string? _connectionString;

    public MqttWorker(IConfiguration config)
    {
        _config = config;
        _connectionString = _config.GetConnectionString("DefaultConnection");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Untuk Versi 5, gunakan MqttClientFactory
        var mqttFactory = new MqttClientFactory();
        using var mqttClient = mqttFactory.CreateMqttClient();

        // Di v5.1.0, builder diakses melalui mqttFactory agar lebih aman
        var mqttOptions = mqttFactory.CreateClientOptionsBuilder()
            .WithTcpServer("broker.hivemq.com", 1883)
            .Build();

        mqttClient.ApplicationMessageReceivedAsync += e =>
        {
            // Gunakan e.ApplicationMessage.Payload (tanpa Segment)
            var payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload); 
            
            try 
            {
                var data = JsonSerializer.Deserialize<SensorData>(payload);
                if (data != null && _connectionString != null)
                {
                    _ = SaveToDatabase(data); 
                    Console.WriteLine($"[DB Saved] {DateTime.Now:HH:mm:ss} | Temp: {data.temperature}°C");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Parsing Error: {ex.Message}");
            }
            return Task.CompletedTask;
        };

        await mqttClient.ConnectAsync(mqttOptions, stoppingToken);

        var subscribeOptions = mqttFactory.CreateSubscribeOptionsBuilder()
            .WithTopicFilter(f => f.WithTopic("factory/line1/machine1/data"))
            .Build();

        await mqttClient.SubscribeAsync(subscribeOptions, stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }

    private async Task SaveToDatabase(SensorData data)
    {
        try 
        {
            using var conn = new MySqlConnection(_connectionString);
            var sql = @"INSERT INTO sensor_logs (asset_id, temperature, vibration, power_kwh) 
                        VALUES (@asset_id, @temperature, @vibration, @power_kwh)";
            await conn.ExecuteAsync(sql, data);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Database Error: {ex.Message}");
        }
    }
}

public class SensorData
{
    public int asset_id { get; set; }
    public string asset_name { get; set; } = string.Empty;
    public double temperature { get; set; }
    public double vibration { get; set; }
    public double power_kwh { get; set; }
}