using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarLibraryFinal
{
    public class Engine
    {
        private int cylinder;
        private double horsepower;
        public int Cylinder
        {
            get { return cylinder; }
            set { cylinder = value; }
        }

        public double Horsepower
        {
            get { return horsepower; }
            set { horsepower = value; }
        }


        public Engine()
        {
            cylinder = 1;
            horsepower = 1.0;
        }

        public Engine(int cylinder, double horsepower)
        {
            this.cylinder = cylinder;
            this.horsepower = horsepower;
        }

        public void Start()
        {
            Console.WriteLine("Engine Starting");
        }

        public void Stop()
        {
            Console.WriteLine("Engine Stopping");
        }


    }
}
