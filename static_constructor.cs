using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_constructor
{
    class Program
    {

        static int i=100;
        static Program()
        {
            Console.WriteLine("static constructor: " + i);

        }

        static void Main(string[] args)
        {
            Program obj = new Program();
            Console.ReadLine();

        }
    }
}
