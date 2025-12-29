using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EventsTask;

namespace EventsTask
{
    internal class WaterHeater
    {
        public double CurrentTemperature { get; private set; }

        public event EventHandler<TemperatureChangedEventArgs> TemperatureChanged;
        public event EventHandler TargetReached;

        public void StartBoiler(double targetTemp)
        {
            Console.WriteLine("Boiler started...");

            while (CurrentTemperature < targetTemp)
            {
                CurrentTemperature += 2;
                TemperatureChanged?.Invoke(this,new TemperatureChangedEventArgs(CurrentTemperature, DateTime.Now));

                Thread.Sleep(500);
            }
            TargetReached?.Invoke(this, EventArgs.Empty);

        }
    }
}
