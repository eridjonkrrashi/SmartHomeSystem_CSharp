public abstract class SmartDevice : IDevice
{
    private readonly Guid _deviceId;
    private bool _powerStatus;
    private readonly DateTime _registeredAt;

    public string DeviceName { get; protected set; }
    public string Location { get; protected set; }

    protected SmartDevice(string name, string location)
    {
        _deviceId = Guid.NewGuid();
        DeviceName = name;
        Location = location;
        _powerStatus = false;
        _registeredAt = DateTime.Now;
    }

    public virtual void TurnOn()
    {
        _powerStatus = true;
    }

    public virtual void TurnOff()
    {
        _powerStatus = false;
    }

    public bool IsOnline()
    {
        return _powerStatus;
    }

    public Guid GetDeviceId()
    {
        return _deviceId;
    }

    public DateTime GetRegistrationTime()
    {
        return _registeredAt;
    }

    public abstract void ShowStatus();
}
