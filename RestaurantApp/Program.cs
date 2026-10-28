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
                List<Restaurant> restaurants = new List<Restaurant>
    {
        new Restaurant(1, "Quanjude Roast Duck", "Beijing Cuisine", 4.5),
        new Restaurant(2, "Donglaishun Hot Pot", "Hot Pot", 4.6),
        new Restaurant(3, "Din Tai Fung", "Taiwanese Cuisine", 4.7)
    };

            }
            public class Restaurant
            {
                public int id { get; set; }
                public string name { get; set; }
                public string type { get; set; }
                public double Rating { get; set; }

                public Restaurant(int id, string name, string type, double Rating)
                {
                    this.id = id;
                    this.name = name;
                    this.type = type;
                    this.Rating = Rating;
                

                }
            }
        }
    }
