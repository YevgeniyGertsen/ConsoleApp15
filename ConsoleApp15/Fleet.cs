using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Fleet
    {
        private List<Garage> garages;
        public Fleet()
        {
            garages = new List<Garage>();
        }

        private void AddGarage(Garage garage)
        {
            garages.Add(garage);
        }

        public void Remove(Garage garage)
        {
            garages.Remove(garage);
        }

        public Vehicle SearchVehicle(string mark)
        {
            foreach (var garage in garages)
            {
                foreach (var vehicle in garage.Vehicles)
                {
                    if (vehicle.Mark == mark)
                        return vehicle;
                }
            }

            return null;
        }
    }
}
