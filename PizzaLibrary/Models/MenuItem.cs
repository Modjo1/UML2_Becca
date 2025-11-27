using PizzaLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibrary.Models
{
    public class MenuItem : IMenuItem
    {
        private int _no;
        private static int _counter = 0;
        public string Description { get ; set ; }
        public string Name { get ; set ; }

        public int No
        {
            get { return _no; }
        }

        public double Price { get ; set ; }
        public MenuType TheMenuType { get ; set ; }

        public MenuItem(string name, double price, string description, MenuType menutype)
        {
            Name = name;
            Price = price;
            Description = description;
            TheMenuType = menutype;
            _no = _counter++;
        }

        public override string ToString()
        {
            return $"\nNumber: {_no}\nItem Name: {Name}\nType: {TheMenuType}\nDescription: {Description}\nPrice: {Price}";
        }



    }
}
