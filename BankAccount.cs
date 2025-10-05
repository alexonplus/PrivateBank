using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrivateBank
{
    public  class BankAccount
    {
        private double LockBalance;

        public double Balance
        {
           get { return LockBalance; }
            set
            {
                if (value < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    
                    Console.WriteLine("You cannot send a negative value.");

                    Console.WriteLine("Please enter a positive value, not a negative one!");
                }
                else
                {
                    LockBalance = value;
                }
            
            }



        }
    
    
    
    
    }
}
