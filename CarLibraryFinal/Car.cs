using CarLibraryFinal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace CarLibraryFinal
{
    public class Car
    {
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public Engine Engine { get; set; }



        public Car()
        {
            Make = "Nissan";
            Model = "Micra";
            Year = 2006;
            Engine = new Engine();

        }

        public Car(string make, string model, int year, Engine engine)
        {
            Make = make;
            Model = model;
            Year = year;
            Engine = engine;
        }

        public void Drive()
        {
            Engine.Start();
            Console.WriteLine("Driving Started");
        }

        public void Stop()
        {
            Engine.Stop();
            Console.WriteLine("Driving Stopped");
        }

    }
}
