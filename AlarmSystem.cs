using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventsTask
{
    public class AlarmSystem
    {
        public void OnTargetReached(object sender, EventArgs e)
        {
            Console.WriteLine("[ALARM] Target temperature reached! Powering off...");
            if(sender is WaterHeater heater)
            {
                Console.WriteLine($"[ALARM] Final Temperature: {heater.TempInFerenidet} °F in {heater.Location}");
            }
        }
    }

}
