using System;

namespace SmartHomeSystem.Devices
{
    using SmartHomeSystem.Core;

    public class SmartThermostat : SmartDevice
    {
        private double _temperature;

        public SmartThermostat(string name, string location)
            : base(name, location)
        {
            _temperature = 22.0;
        }

        public void SetTemperature(double temperature)
        {
            if (temperature < 10.0 || temperature > 35.0)
                throw new ArgumentOutOfRangeException(nameof(temperature), "Temperature must be between 10 and 35 degrees.");
            _temperature = temperature;
        }

        public override void ShowStatus()
        {
            Console.WriteLine($"[SmartThermostat] {DeviceName} in {Location} - Status: {(IsOnline() ? "On" : "Off")}, Temperature: {_temperature}°C");
        }
    }
}
