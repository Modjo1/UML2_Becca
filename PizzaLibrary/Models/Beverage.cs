using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibrary.Models
{
    public class Beverage : MenuItem
    {
        public bool Alcohol { get; set; }
        public Beverage(string name, double price, string description, MenuType menutype, bool alcohol) : base(name, price, description, menutype)
        {
            Alcohol = alcohol;
        }

        public override string ToString()
        {
            return $"To your order you want {Name} and there is {(Alcohol ? "Alcohol in it" : "no alcohol in it")} \nthe price is {Price}";
            
        }
    }
}
