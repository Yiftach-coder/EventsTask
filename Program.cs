using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventsTask
{
    class Program
    {
        public static async Task Main(string[] args)
        {
           
            List<WaterHeater> waterHeaters = new List<WaterHeater>
            {
                new WaterHeater("Home"),
                new WaterHeater("Office"),
                new WaterHeater("School")
            };

            
            DisplayUnit display = new DisplayUnit();
            AlarmSystem alarm = new AlarmSystem();

            
            foreach (var heater in waterHeaters)
            {
                heater.TargetReached += alarm.OnTargetReached;
                heater.TemperatureChanged += display.OnTemperatureChanged;
            }

            
            Dictionary<Task, WaterHeater> taskMap = new Dictionary<Task, WaterHeater>();

            foreach (var heater in waterHeaters)
            {
                
                Task t = heater.StartBoilerAsync(20);
                taskMap[t] = heater;
            }

            
            Task firstFinished = await Task.WhenAny(taskMap.Keys);
            Console.WriteLine($"\nFIRST FINISHED: {taskMap[firstFinished].Location}\n");

            
            await Task.WhenAll(taskMap.Keys);
            Console.WriteLine("ALL heaters finished heating.\n");

            
            Console.WriteLine("Heating costs:");
            foreach (var heater in waterHeaters)
            {
                double cost = await heater.CalculateHeatingCostAsync();
                Console.WriteLine($"- {heater.Location}: {cost:F2} ₪");
            }

            Console.WriteLine("\nDone.");
        }
    }
}
