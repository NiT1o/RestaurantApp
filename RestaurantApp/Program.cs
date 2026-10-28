using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
        public class Restaurant
        {
            public int id { get; set; }
            public string name { get; set; }
            public string type{ get; set; }
            public double Rating { get; set; }

        }
    }
}
