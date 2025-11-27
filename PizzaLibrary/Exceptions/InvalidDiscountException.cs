using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibrary.Exceptions
{
    public class InvalidDiscountException : Exception
    {
        public InvalidDiscountException(string message):base (message)//Exception har sin egen message "default" ellers skriver vi det også når vi kalder exceptionen
        {
            
        }


    }
}
