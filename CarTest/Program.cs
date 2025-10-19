using CarLibraryFinal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CarTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Engine engine = new Engine();
            Engine engine1 = new Engine(4, 210.0);
            Car car1 = new Car("Ford", "Fiesta", 2016, Engine);

            car1.Drive();
            car1.Stop();
        }
    }
}