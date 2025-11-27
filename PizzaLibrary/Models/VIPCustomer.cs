using PizzaLibrary.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibrary.Models
{
    public class VIPCustomer : Customer
    {
        private int _discount;

        public int Discounts
        {
            get { return _discount; }
            set
            {
                if (value > 25 || value < 1)
                {
                    throw new InvalidDiscountException("invalid dicasount");
                }
                else
                {
                    _discount = value;
                }
            }
        }
        /*public int Discount { get; set; }*/// can sættes med fra program and cheat the system

        public VIPCustomer(string name, string mobile, string address, int discount) : base(name, mobile, address)
        {
            if (discount < 1 || discount > 25)
            {
                throw new InvalidDiscountException("Illegal Discount");
            }
                _discount = discount;
        }

        public override string ToString()
        {
            return $"Congradulations {Name}, You have now become a VIP Customer.\n" +
                $"Customer ID: {Id}\nName: {Name}\nMobile: {Mobile}\nAddress: {Address}" +
                $"\n{Name} has the discount of {_discount}%";
        }
        
    }
}
