using System;

namespace SmartHomeSystem.Devices
{
    using SmartHomeSystem.Core;

    public class SmartLight : SmartDevice
    {
        private int _brightness;
        private string _color;

        public SmartLight(string name, string location)
            : base(name, location)
        {
            _brightness = 50;
            _color = "White";
        }

        public void SetBrightness(int level)
        {
            if (level < 0 || level > 100)
                throw new ArgumentOutOfRangeException(nameof(level), "Brightness must be between 0 and 100.");
            _brightness = level;
        }

        public void ChangeColor(string color)
        {
            if (string.IsNullOrWhiteSpace(color))
                throw new ArgumentException("Color cannot be empty.");
            _color = color;
        }

        public override void ShowStatus()
        {
            Console.WriteLine($"[SmartLight] {DeviceName} in {Location} - Status: {(IsOnline() ? "On" : "Off")}, Brightness: {_brightness}%, Color: {_color}");
        }
    }
}
