using System;
using System.Collections.Generic;
using MySmartHome.Devices;

namespace SmartHomeSystem
{
    public class SmartHomeController
    {
        public event Action<string> OnDayTimeChanged;
        public event Action<int> OnTemperatureChanged;
        public event Action OnMotionDetected;

        private readonly List<ISmartDevice> devices = new List<ISmartDevice>();
        private readonly EventLogger logger = new EventLogger();

        public void RegisterDevice(ISmartDevice device)
        {
            if (device == null)
            {
                logger.Log("Attempted to register a null device.");
                return;
            }

            devices.Add(device);
            logger.Log("Device registred: " + device.GetType().Name);
        }

        public void ChangeDayTime(string timeOfDay)
        {
            Console.WriteLine($"Event: Daytime changed to {timeOfDay}.");
            logger.Log($"Daytime changed to {timeOfDay}.");
            OnDayTimeChanged?.Invoke(timeOfDay);
        }

        public void ChangeTemperature(int temperature)
        {
            Console.WriteLine($"Event: Temperature changed to {temperature}.");
            logger.Log($"Temperature changed to {temperature}.");
            OnTemperatureChanged?.Invoke(temperature);
        }

        public void DetectMotion()
        {
            Console.WriteLine("Event: Motion detected.");
            logger.Log("Motion detected.");
            OnMotionDetected?.Invoke();
        }

        public void TriggerDevice(string deviceName, string command)
        {
            var device = devices.Find(d => 
            d.GetType().Name.Equals(deviceName, StringComparison.OrdinalIgnoreCase));

            if (device == null)
            {
                logger.Log($"Device not found: {deviceName}.");
                Console.WriteLine($"Device not found.");
                return;
            }

            logger.Log($"Manual command '{command}' sent to {deviceName}.");
            device.ExecuteCommand(command);
        }

        public void ShowLog()
        {
            logger.ShowLog();
        }
    }
}
