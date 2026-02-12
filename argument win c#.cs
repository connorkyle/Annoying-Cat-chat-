using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace argument_winner_in_c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 9999; i++) // loop
            {
                Console.WriteLine("meow");
                Console.Write("What'd you make of that? ");

                Console.ReadLine();

                Console.WriteLine("I don't actually care, I'm a cat."); // epic comeback
            }

            for (int i = 0; i < 9999; i++)
            {

                Console.WriteLine("meow"); // failsafe in case user responds 9999 times

            }



        }
    }
}
