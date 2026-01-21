using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    public class Motocycle : Vehicle
    {
        public string CusovType { get; set; }
        public bool HasBox { get; set; }
        public Motocycle(string mark, string model, int year) : base(mark, model, year)
        {
        }
    }
}
