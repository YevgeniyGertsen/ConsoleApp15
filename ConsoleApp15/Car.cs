using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Car : Vehicle
    {
        public int DoorsAmoubt { get; set; }
        public string TransmissionType { get; set; }
        public Car(string mark, string model, int year) : base(mark, model, year)
        {
        }


    }
}
