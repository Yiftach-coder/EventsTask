using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventsTask;

namespace EventsTask
{
    public class DisplayUnit
    {
        public void OnTemperatureChanged(object sender, TemperatureChangedEventArgs e)
        {
            Console.WriteLine($"[Display] Current Temperature: {e.CurrentTemperature} at {e.TimeMeasured:HH:mm:ss}");
        }
    }

}
