namespace CloudApp.Domain;

// Domain entity — no framework dependencies (Clean Architecture inner ring).
public class Device
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string IpAddress { get; set; } = "";
    public DeviceStatus Status { get; set; }
}

public enum DeviceStatus { Unknown, Online, Offline }
