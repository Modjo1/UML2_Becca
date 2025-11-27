using PizzaLibrary.Data;
using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace PizzaLibrary.Services
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private List<MenuItem> _menuItemList;
        public int Count
        {
            get { return _menuItemList.Count; }
        }

        public MenuItemRepository()
        {
            _menuItemList = MockData.MenuItemData;
        }

        public void AddMenuItem(MenuItem menuItem)
        {
            if (menuItem != null)
            {
                _menuItemList.Add(menuItem);
            }
        }

        public List<MenuItem> GetAll()
        {
            return _menuItemList;
            //List<MenuItem> returnList = new List<MenuItem>();
            //foreach (MenuItem m in _menuItemList)
            //{
            //    returnList.Add(m);
            //}
            //return returnList;
        }

        public MenuItem? GetMenuItemByNo(int no)
        {
            foreach (MenuItem m in _menuItemList)
            {
                if (m.No == no)
                {
                    Console.WriteLine(m.ToString());
                }

            }
            return null;
        }

        public void PrintAllMenuItems()
        {
            foreach (MenuItem m in _menuItemList)
            {
                Console.WriteLine(m.ToString());
            }
        }

        public void RemoveMenuItem(int no)
        {
            foreach (MenuItem menuItem in _menuItemList)
            {
                if (menuItem.No == no)
                {
                    _menuItemList.Remove(menuItem);
                    return;
                }
            }
            //Lav eventuelt somm for og while loop

        }


        //public string? WhatMenyType(MenuType menuType)
        //{
        //    foreach(MenuItem m in _menuItemList)
        //    {
        //        if (m.TheMenuType == menuType)
        //        {
        //            return menuType.ToString();
        //        }
        //    }
        //    return null;
        //}
        public List<MenuItem> WhatMenyType(MenuType menuType)
        {
            List<MenuItem> itemOfType = new List<MenuItem>();
            foreach (MenuItem m in _menuItemList)
            {
                if (m.TheMenuType == menuType)
                {
                    itemOfType.Add(m);
                }
            }
            return itemOfType;
        }

        public MenuItem FindMostExpensiveSpecificMenuItem(MenuType menuType)
        {
            List<MenuItem> priceList = WhatMenyType(menuType);
            if (priceList != null && priceList.Count > 0)
            {
                MenuItem mostexpensive = priceList[0];
                foreach (MenuItem m in priceList)
                {
                    if (m.Price > mostexpensive.Price)
                    {
                        mostexpensive = m;
                    }
                }

                return mostexpensive;
            }
            return null;
        }

        public MenuItem MostPizzaPrice()
        {
            MenuItem mostexpensive = _menuItemList[0];
            foreach (MenuItem m in _menuItemList)
            {
                if (m.TheMenuType.ToString().StartsWith("PIZZE"))
                {
                    if (m.Price > mostexpensive.Price)
                    {
                        mostexpensive = m;
                    }
                }
            }
            return mostexpensive;
        }

        public void MenuCart()
        {
            Dictionary<string, string> catagories = new Dictionary<string, string>()
            {
                { "PIZZECLASSSICHE", "Classiske Pizzas" },
                { "PIZZESPECIALI", "Speciale Pizzas" },
                { "SANDWICHES", "Sandwishes" },
                { "BRUCHETTA_CROSTINO", "Bruchetta Crostino" },
                { "SALATER", "Salater" },
                { "PASTAALFORNO", "Pasta Retter" },
                { "TILBEHØR", "Tilbehør" }
            };

            List<string> printed = new List<string>();

            foreach (MenuItem m in _menuItemList)
            {
                string type = m.TheMenuType.ToString();
                string foundKey = null;

                foreach (var menu in catagories)
                {
                    if (type.StartsWith(menu.Key))
                    {
                        foundKey = menu.Key;
                        break; 
                    }
                }
                if (foundKey != null)
                {
                    if (!printed.Contains(foundKey))
                    {
                        Console.WriteLine($"\n\t{catagories[foundKey]}:\n");
                        printed.Add(foundKey);
                    }

                    Console.WriteLine(m.ToString());
                }

            }
        }
        //
        //    foreach (MenuItem m in _menuItemList)
        //    {
        //        if (m.TheMenuType.ToString().StartsWith("PIZZECLASSSICHE"))
        //        {
        //            Console.WriteLine("\n\tClassiske Pizzas: \n");
        //            Console.WriteLine(m.ToString());
        //        }
        //        else if (m.TheMenuType.ToString().StartsWith("PIZZESPECIALI"))
        //        {
        //            Console.WriteLine("\n\tSpeciale Pizzas:  \n");
        //            Console.WriteLine(m.ToString());
        //        }
        //        else if (m.TheMenuType.ToString().StartsWith("SANDWICHES"))
        //        {
        //            Console.WriteLine("\n\tSandwishes:  \n");
        //            Console.WriteLine(m.ToString());
        //        }
        //        else if (m.TheMenuType.ToString().StartsWith("BRUCHETTA_CROSTINO"))
        //        {
        //            Console.WriteLine("\n\tBruchetta Crostino: \n");
        //            Console.WriteLine(m.ToString());
        //        }
        //        else if (m.TheMenuType.ToString().StartsWith("SALATER"))
        //        {
        //            Console.WriteLine("\n\tSalater:  \n");
        //            Console.WriteLine(m.ToString());
        //        }
        //        else if (m.TheMenuType.ToString().StartsWith("PASTAALFORNO"))
        //        {
        //            Console.WriteLine("\n\tPasta Retter: \n");
        //            Console.WriteLine(m.ToString());
        //        }
        //        else if (m.TheMenuType.ToString().StartsWith("TILBEHØR"))
        //        {
        //            Console.WriteLine("\n\tTilbehør:  \n");
        //            Console.WriteLine(m.ToString());
        //        }
        //    }
        //    //Console.WriteLine("\n\tPizza Classics: ");
        //WhatMenyType(MenuType.PIZZECLASSSICHE);
        //Console.WriteLine("\n\tSpeciale Pizza: ");
        //WhatMenyType(MenuType.PIZZESPECIALI);
        //Console.WriteLine("\n\tSandwiches: ");
        //WhatMenyType(MenuType.SANDWICHES);
        //Console.WriteLine("\n\tBruchetta: ");
        //WhatMenyType(MenuType.BRUCHETTA_CROSTINO);
        //Console.WriteLine("\n\tSalatter: ");
        //WhatMenyType(MenuType.SALATER);
        //Console.WriteLine("\n\tPasta: ");
        //WhatMenyType(MenuType.PASTAALFORNO);
        //Console.WriteLine("\n\tExtra Tilbehør: ");
        //WhatMenyType(MenuType.TILBEHØR);

    }
}
