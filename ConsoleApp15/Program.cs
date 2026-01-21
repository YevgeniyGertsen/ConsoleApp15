using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var v = new Vehicle("volkswagen", "b3", 1998);
            var c = new Car("Audi", "12312", 2000);
            var m = new Motocycle("Sakura", "red", 12321);

            var garage = new Garage();
            garage.AddVehicle(v);
            garage.AddVehicle(c);
            garage.AddVehicle(m);

            foreach (var v1 in garage.Vehicles)
            {
                Console.WriteLine(v1);
            }

            garage.RemoveVehicle(v);
            Console.WriteLine("\n");

            foreach (Vehicle v1 in garage.Vehicles)
            {
                Console.WriteLine(v1);
            }

            Console.ReadLine();
        }
    }
}
