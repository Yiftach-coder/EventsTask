using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventsTask
{
    class Program
    {
        static void Main(string[] args)
        {
            WaterHeater heater = new WaterHeater();
            DisplayUnit display = new DisplayUnit();
            AlarmSystem alarm = new AlarmSystem();

            heater.TemperatureChanged += display.OnTemperatureChanged;
            heater.TargetReached += alarm.OnTargetReached;

            heater.StartBoiler(30);

            Console.WriteLine("Done.");
        }
    }

}
