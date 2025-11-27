using PizzaLibrary.Exceptions;
using PizzaLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace PizzaLibrary.Models
{
    public class Customer : ICustomer
    {
        private int _id;
        private static int _counter = 0;
        public string Address { get; set; }
        public bool ClubMember { get ; set ; }

        public int Id
        {
            get { return _id; }
        }

        private string _mobile;
        public string Mobile 
        {
            get { return _mobile; }
            set {_mobile = value; } 
        }
        public string Name { get ; set ; }

        public Customer(string name, string mobile, string address)
        {
            _id = _counter++;
            Name = name;
            //if (mobile != null)
            //{
            //    throw new CustomerMobileNumberExist("Couldt create Customer Already Excist");
            //}
            Mobile = mobile;
            Address = address;
        }

        public override string ToString()
        {
            return $"Customer ID: {_id}\nName: {Name}\nMobile: {Mobile}\nAddress: {Address} \nClubmember: {(ClubMember? "Yes":"No")}\n";
        }


    }
}
