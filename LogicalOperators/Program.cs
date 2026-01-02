using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicalOperators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //bool is a data type used to store Ture (or) False.
            bool a = true, b = false, result;

            /* CASES : 
                 True && True  = True
                 True && False = False
                 False && False = False

                 True || True  = True
                 True || False = True
                 False || False = False

                 !True = False
                 !False = True
            */

            //AND Operator
            result = a && b;
            Console.WriteLine("AND Operator :" + result);

            //OR Operator
            result = a || b;
            Console.WriteLine("Or Operator :" + result);

            //NOT Operator
            result = !a;
            Console.WriteLine("NOT Operator :" + result);
            Console.ReadLine();


        }
    }
}
