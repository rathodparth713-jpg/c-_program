using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace destructor
{
    class program
    {
        public program()
        {
            Console.WriteLine("constructor");

        }
        ~program()
        {
            Console.WriteLine("destructor");
        }
        static void Main(string[] args)
        {
            program obj = new program();
            obj = null;
            GC.Collect();
            Console.ReadLine();

        }
    }
}
