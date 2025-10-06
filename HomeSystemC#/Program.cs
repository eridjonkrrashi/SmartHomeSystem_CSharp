using System;
using SmartHomeSystem.Devices;
using SmartHomeSystem.Management;
using SmartHomeSystem.User;

namespace SmartHomeSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            var light1 = new SmartLight("Living Room Light", "Living Room");
            var light2 = new SmartLight("Bedroom Light", "Bedroom");
            var thermostat = new SmartThermostat("Main Thermostat", "Hallway");
            var frontDoorLock = new SmartLock("Front Door Lock", "Entrance");

            var deviceManager = new DeviceManager<SmartDevice>();

            deviceManager.AddDevice(light1);
            deviceManager.AddDevice(light2);
            deviceManager.AddDevice(thermostat);
            deviceManager.AddDevice(frontDoorLock);

            deviceManager.TurnAllOn();

            light1.SetBrightness(75);
            light1.ChangeColor("Warm White");

            light2.SetBrightness(60);
            light2.ChangeColor("Blue");

            thermostat.SetTemperature(21.5);

            frontDoorLock.Unlock();

            Console.WriteLine("\n--- Device Statuses ---");
            deviceManager.ShowAllDeviceStatus();

            var home = new Home("123 Smart Street");
            home.AssignDevice(light1);
            home.AssignDevice(light2);
            home.AssignDevice(thermostat);
            home.AssignDevice(frontDoorLock);

            Console.WriteLine("\n--- Devices Assigned to Home ---");
            foreach (var device in home.GetDevices())
            {
                Console.WriteLine($"-> {device.DeviceName} ({device.GetType().Name}) in {device.Location}");
            }

            deviceManager.TurnAllOff();
            Console.WriteLine("\n--- Final Status After Turning Everything Off ---");
            deviceManager.ShowAllDeviceStatus();
        }
    }
}
