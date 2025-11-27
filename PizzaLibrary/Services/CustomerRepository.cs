 using PizzaLibrary.Data;
using PizzaLibrary.Exceptions;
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
    public class CustomerRepository : ICustomerRepository
    {
        private Dictionary<string, Customer> _customers;
        public int Count
        {
            get { return _customers.Count; }
        }

        public CustomerRepository()
        {
            //_customer = new Dictionary<string, Customer>(); dont need this one because in the MockData those it 
            _customers = MockData.CustomerData;
        }


        public void AddToClub(string mobile)
        {
            //_customers[mobile].ClubMember = true;
            foreach (Customer c in _customers.Values)
            {
                if (c.Mobile == mobile)
                {
                    c.ClubMember = true;
                    Console.WriteLine($"{c.Name} has been added to the clubmembership!!!\n CONGRADUATION!!");
                }
            }
            
        }

        public List<Customer> GetAllClubMembers()
        {
            List<Customer> returnlist = new List<Customer>();
            foreach (Customer CM in _customers.Values)
            {
                if (CM.ClubMember == true)
                {
                    //Console.WriteLine($"Customer: {CM.Name} is a ClubMember: {CM.ClubMember}");
                    returnlist.Add(CM);

                }
            }
            //Console.WriteLine("this is the total clubmembers there are " + returnlist.Count);
            return returnlist;
        }

        public void AddCustomer(Customer customer)
        {
            if (_customers.ContainsKey(customer.Mobile) != true)
                _customers.Add(customer.Mobile, customer);
            else
            {
                throw new CustomerMobileNumberExist("The number already exist");
            }
        }

        public List<Customer> GetAll()
        {
            List<Customer> returnList = new List<Customer>();
            foreach (Customer c in _customers.Values)
            {
                returnList.Add(c);
            }
            return returnList;
            //return _customers.Values.ToList();
        }

        public Customer? GetCustomerByMobile(string mobile)
        {
            if (_customers.ContainsKey(mobile))
            {
                return _customers[mobile];
            }
            return null;
        }

        public void PrintAllCustomers()
        {
            foreach (Customer c in _customers.Values)
            {
                Console.WriteLine(c.ToString());
            }
        }

        public void RemoveCustomer(string mobile)
        {
            _customers.Remove(mobile);
        }


        public int CountLocateRoskilde()
        {
            string searchDescription = "Roskilde";
            int antalCustomersInRoskilde = 0;
            foreach (Customer c in _customers.Values)
            {
                if (c.Address.ToLower().Contains(searchDescription.ToLower()))
                {
                    antalCustomersInRoskilde++;
                }
            }
            return antalCustomersInRoskilde;

        }


    }
}
