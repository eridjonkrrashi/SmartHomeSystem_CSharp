using System.Collections.Generic;

namespace SmartHomeSystem.User
{
    using SmartHomeSystem.Core;

    public class Home
    {
        public string Address { get; private set; }
        private readonly List<SmartDevice> _devices;

        public Home(string address)
        {
            Address = address;
            _devices = new List<SmartDevice>();
        }

        public void AssignDevice(SmartDevice device)
        {
            if (device != null)
                _devices.Add(device);
        }

        public IEnumerable<SmartDevice> GetDevices()
        {
            return _devices.AsReadOnly();
        }
    }
}
