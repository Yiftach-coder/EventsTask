using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventsTask
{
    public class TemperatureChangedEventArgs : EventArgs
    {
        public double CurrentTemperature { get; }
        public DateTime TimeMeasured { get; }

        public TemperatureChangedEventArgs(double temp)
        {
            CurrentTemperature = temp;
            TimeMeasured = DateTime.Now;
        }
    }

}
