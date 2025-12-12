using System;
using System.Collections.Generic;

namespace MySmartHome.Devices
{
    public class Light : ISmartDevice
    {
        private bool isOn;

        public void HandleEvent(string eventType, object eventData)
        {
            if (eventType == "DayTimeChanged")
            {
                string time = (string)eventData;

                if (time == "Morning" && !isOn)
                {
                    isOn = true;
                    Console.WriteLine("Light turned ON (Morning).");
                }
                else if (time == "Night" && isOn)
                {
                    isOn = false;
                    Console.WriteLine("Light turned OFF (Night).");
                }
            }
        }

        public void Configure(Dictionary<string, object> settings)
        {
            Console.WriteLine("Light configuration applied.");
        }

        public void ExecuteCommand(string command)
        {
            if (command == "On")
            {
                isOn = true;
                Console.WriteLine("Light manually turned ON.");
            }
            else if (command == "Off")
            {
                isOn = false;
                Console.WriteLine("Light manually turned OFF.");
            }
            else
            {
                Console.WriteLine($"Unknown command for Light: {command}");
            }
        }
    }
}
