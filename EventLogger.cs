using System;
using System.Collections.Generic;

namespace SmartHomeSystem
{
    public class EventLogger
    {
        private readonly List<string> log = new List<string>();

        public void Log(string message)
        {
            string empty = $"[{DateTime.Now:HH:mm:ss}] {message}";
            log.Add(empty);
            Console.WriteLine(empty);
        }

        public void ShowLog()
        {
            if (log.Count == 0)
            {
                Console.WriteLine("Log is empty.");
                return;
            }

            Console.WriteLine("=== Event Log ===");
            foreach (var e in log)
            {
                Console.WriteLine(e);
            }
        }
    }
}
