using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{


    public class Vehicle
    {
        public string Mark { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        public Vehicle(string mark, string model, int year)
        {
            Mark = mark;
            Model = model;
            Year = year;
        }

        public void RunEngine()
        {
            Console.WriteLine("run engine");
        }

        public void StopEngine()
        {
            Console.WriteLine("stop enginge");
        }

        public override string ToString()
        {
            return $"Mark: {Mark} Model: {Model} Year: {Year}";
        }
    }
}
