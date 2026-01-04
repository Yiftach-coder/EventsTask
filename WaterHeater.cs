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
        private double CurrentTemperature;
        public string Location { get; set; }
        public string TempInFerenidet
        {
            get
            {
                return ((CurrentTemperature * 9 / 5) + 32).ToString("F1");
            }
        }
        public event EventHandler<TemperatureChangedEventArgs> TemperatureChanged;
        public event EventHandler TargetReached;

        public async Task StartBoilerAsync(double targetTemp)
        {
            Console.WriteLine("Boiler started...");

            while (CurrentTemperature < targetTemp)
            {
                await Task.Delay(5000);
                CurrentTemperature += 1;
                TemperatureChanged?.Invoke(this, new TemperatureChangedEventArgs(CurrentTemperature));
            }
            TargetReached?.Invoke(this, EventArgs.Empty);
        }
        public async Task<double> CalculateHeatingCostAsync()
        {
            Random rnd = new Random();
            int rand = rnd.Next(2, 21);
            Console.WriteLine("Thinking...");
            await Task.Delay(3000);
            return (rand * CurrentTemperature) + 0.18 * (rand * CurrentTemperature);
        }

        public WaterHeater(string location)
        {
            Location = location;
        }
    }
}
