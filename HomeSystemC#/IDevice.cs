namespace SmartHomeSystem.Core
{
    public interface IDevice
    {
        void TurnOn();
        void TurnOff();
        bool IsOnline();
    }
}
