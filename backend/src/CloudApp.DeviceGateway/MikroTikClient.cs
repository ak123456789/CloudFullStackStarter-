using System.Net.Http.Json;

namespace CloudApp.DeviceGateway;

// Bridges MikroTik hardware to the cloud: talks RouterOS v7 REST API,
// normalizes telemetry, and (in production) forwards to Azure IoT Hub / AWS IoT Core over MQTT.
public class MikroTikClient
{
    private readonly HttpClient _http;
    public MikroTikClient(HttpClient http) => _http = http;

    // GET /rest/system/resource on the router (RouterOS v7+)
    public Task<RouterHealth?> GetHealthAsync(CancellationToken ct = default)
        => _http.GetFromJsonAsync<RouterHealth>("/rest/system/resource", ct);
}

public record RouterHealth(string Uptime, int CpuLoad, long FreeMemory);
