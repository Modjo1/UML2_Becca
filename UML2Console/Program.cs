// See https://aka.ms/new-console-template for more information
using PizzaLibrary.Exceptions;
using PizzaLibrary.Models;
using PizzaLibrary.Services;

Console.WriteLine("Hello, World!");


CustomerRepository cRepo = new CustomerRepository();
Console.WriteLine("Antal kunder i kartoteket " + cRepo.Count);

Console.WriteLine();
Console.WriteLine("Here we print out all the information/Get all");
List<Customer> allCustomers = cRepo.GetAll();
foreach (Customer c in allCustomers)
{
    Console.WriteLine(c.ToString());
}

Console.WriteLine();
Console.WriteLine("a new customer has been added!!!");
Customer c1 = new Customer("Dave", "45378932", "MakeWay 75");
cRepo.AddCustomer(c1);

Console.WriteLine(c1);

Console.WriteLine("Antal kunder i kartoteket " + cRepo.Count);

Console.WriteLine();
Console.WriteLine("this is the info for finding a customer by mobile");
Console.WriteLine(cRepo.GetCustomerByMobile("14141414"));

//Console.WriteLine();
//Console.WriteLine("we remove a customer");
//cRepo.RemoveCustomer("14141414");

Console.WriteLine("Antal kunder i kartoteket " + cRepo.Count);
Console.WriteLine();

Console.WriteLine("Printing all info from the list");
cRepo.PrintAllCustomers();

Console.WriteLine();
Console.WriteLine();




MenuItemRepository mRepo = new MenuItemRepository();
Console.WriteLine("antal Menuitems i alt " + mRepo.Count);
MenuItem m1 = new MenuItem("Unicorn", 255.3, "ham, bacon", MenuType.PIZZECLASSSICHE);
mRepo.AddMenuItem(m1);
Console.WriteLine("we have addet a new item");
Console.WriteLine("antal Menuitems i alt " + mRepo.Count);


Console.WriteLine();
Console.WriteLine("here we get all information");
List<MenuItem> AllMenuItems = mRepo.GetAll();
foreach (MenuItem m in AllMenuItems)
{
    Console.WriteLine(m.ToString());
}


Console.WriteLine();
Console.WriteLine("here we print all information");
mRepo.PrintAllMenuItems();


Console.WriteLine();
Console.WriteLine("antal Menuitems i alt " + mRepo.Count);
Console.WriteLine("We Delete Menu thing");
mRepo.RemoveMenuItem(5);
Console.WriteLine();
Console.WriteLine("antal Menuitems i alt " + mRepo.Count);
Console.WriteLine();

Console.WriteLine("we are looking for pizza number 3 \n" + mRepo.GetMenuItemByNo(3));


Console.WriteLine();
Console.WriteLine("Alle vores clubmembers");
//cRepo.GetAllClubMembers();

mRepo.PrintAllMenuItems();

Console.WriteLine();
Console.WriteLine("adding 1 person to the clubmembership");

cRepo.AddToClub("12121212");


//cRepo.GetAllClubMembers();

Console.WriteLine();
Console.WriteLine("more Clubmembers");
cRepo.AddToClub("45378932");
Console.WriteLine("All clubmembers");
List<Customer> clubMembers = cRepo.GetAllClubMembers();
Console.WriteLine(clubMembers.Count);
Console.WriteLine();

//cRepo.GetAllClubMembers();


Console.WriteLine();
Console.WriteLine("finding people with an address in roskilde");
int antal = cRepo.CountLocateRoskilde();
Console.WriteLine("We have this many customers in Roskilde " + antal);


Console.WriteLine();
Console.WriteLine("we are looking for a specific meny type");
mRepo.WhatMenyType(MenuType.PIZZECLASSSICHE);

Console.WriteLine();
Console.WriteLine("getting a specific highest price");
Console.WriteLine(mRepo.FindMostExpensiveSpecificMenuItem(MenuType.PIZZECLASSSICHE));
Console.WriteLine("done with that");

MenuItem Menu6 = new MenuItem("Pecific", 301.53, "bearnies, beacon, salat, skinke", MenuType.PIZZESPECIALI);
mRepo.AddMenuItem(Menu6);

Console.WriteLine();
Console.WriteLine("the highst price for all Pizzas");
MenuItem mex = mRepo.MostPizzaPrice();
Console.WriteLine("this is the most expensive" + mex);

Console.WriteLine();
Console.WriteLine("Hele Menu kortet:");
mRepo.MenuCart();
Console.WriteLine();

Console.WriteLine("Adding a new VIP Customer");
VIPCustomer vip1 = new VIPCustomer("Stacie", "34251656", "Awayway 12", 15);

Console.WriteLine(vip1);
Console.WriteLine();

//det bliver ulovligt fordi det er en singleton
CompanyInfo c15 = CompanyInfo.Instance;
c1.Name = "Big Mama";

//CompanyInfo c2 = new CompanyInfo();

CompanyInfo c2 =  CompanyInfo.Instance;
try
{
    VIPCustomer vipc = new VIPCustomer("Peter", "43221454", "DayWay 43", 15);
    vipc.Discounts = 10;
}
catch(InvalidDiscountException ide)
{
    Console.WriteLine(ide.Message);
}
catch (Exception exp)
{
    Console.WriteLine(exp.Message);
}

Console.WriteLine();
Beverage wine = new Beverage("White Wine", 167.23, "White Wine from Itali", MenuType.TILBEHØR, true);
Console.WriteLine(wine);

Console.WriteLine();
Beverage SCola = new Beverage("Cola", 65.55, "Stor Cola", MenuType.TILBEHØR, false);
Console.WriteLine(SCola);
Console.WriteLine();


try
{
    Customer c8 = new Customer("Dave", "45378932", "MakeWay 75");
}
catch
{
    throw new CustomerMobileNumberExist("This Customer already Excist");
}


