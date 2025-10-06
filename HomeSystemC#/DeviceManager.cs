using System;
using System.Collections.Generic;

namespace SmartHomeSystem.Management
{
    using SmartHomeSystem.Core;

    public class DeviceManager<T> where T : SmartDevice
    {
        private readonly List<T> _devices;

        public DeviceManager()
        {
            _devices = new List<T>();
        }

        public void AddDevice(T device)
        {
            if (device == null)
                throw new ArgumentNullException(nameof(device));
            _devices.Add(device);
        }

        public void RemoveDevice(Guid deviceId)
        {
            _devices.RemoveAll(d => d.GetDeviceId() == deviceId);
        }

        public void ShowAllDeviceStatus()
        {
            foreach (var device in _devices)
            {
                device.ShowStatus();
            }
        }

        public void TurnAllOn()
        {
            foreach (var device in _devices)
            {
                device.TurnOn();
            }
        }

        public void TurnAllOff()
        {
            foreach (var device in _devices)
            {
                device.TurnOff();
            }
        }

        public IEnumerable<T> GetAllDevices()
        {
            return _devices.AsReadOnly();
        }
    }
}
