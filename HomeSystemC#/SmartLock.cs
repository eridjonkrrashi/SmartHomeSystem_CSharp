using System;

namespace SmartHomeSystem.Devices
{
    using SmartHomeSystem.Core;

    public class SmartLock : SmartDevice
    {
        private bool _isLocked;

        public SmartLock(string name, string location)
            : base(name, location)
        {
            _isLocked = true;
        }

        public void Lock()
        {
            _isLocked = true;
        }

        public void Unlock()
        {
            _isLocked = false;
        }

        public override void ShowStatus()
        {
            Console.WriteLine($"[SmartLock] {DeviceName} at {Location} - Status: {(IsOnline() ? "Online" : "Offline")}, Lock: {(_isLocked ? "Locked" : "Unlocked")}");
        }

        public bool IsLocked()
        {
            return _isLocked;
        }
    }
}
