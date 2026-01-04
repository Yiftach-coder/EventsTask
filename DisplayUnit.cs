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
            WaterHeater heater = sender as WaterHeater;
            
            
            Console.WriteLine($"[Display] Current Temperature: {e.CurrentTemperature} in {heater.Location} at {e.TimeMeasured:HH:mm:ss}");
           
        }
    }

}
