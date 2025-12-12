using System;
using System.Collections.Generic;

namespace MySmartHome.Devices
{
    public class Heater : ISmartDevice
    {
        private int minTemperature = 10;
        private bool isOn;

        public void HandleEvent(string eventType, object eventData)
        {
            if (eventType == "TemperatureChanged")
            {
                int temperature = (int)eventData;

                if (temperature < minTemperature && !isOn)
                {
                    isOn = true;
                    Console.WriteLine("Heater turned ON (Low Temperature).");
                }
                else if (temperature >= minTemperature && isOn)
                {
                    isOn = false;
                    Console.WriteLine("Heater turned OFF (Temperature Normal).");
                }
            }
        }

        public void Configure(Dictionary<string, object> settings)
        {
            if (settings.ContainsKey("MinTemperature")) minTemperature = (int)settings["MinTemperature"];

            Console.WriteLine($"Heater configured: MinTemperature = {minTemperature}°C");
         
        }

        public void ExecuteCommand(string command)
        {
            if (command == "On")
            {
                isOn = true;
                Console.WriteLine("Heater manually turned ON.");
            }
            else if (command == "Off")
            {
                isOn = false;
                Console.WriteLine("Heater manually turned OFF.");
            }
            else
            {
                Console.WriteLine($"Unknown command for Heater: {command}");
            }
        }
    }
}
