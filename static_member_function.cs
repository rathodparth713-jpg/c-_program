using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_member_function
{
    class Program
    {
        public static int mul(int a, int b,int c)
        {
            return a * b * c;
        }
        static void Main(string[] args)
        {
            Console.WriteLine(Program.mul(5, 5, 5));
            Console.ReadLine();
        }
    }
}
