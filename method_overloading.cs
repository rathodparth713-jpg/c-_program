using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace method_overloading
{
    class Program
    {
        public int add()
        {
            return 0;
        }
        public int add(int a,int b)
        {
            return a + b;
        }
        public int add(int a,int b,int c)
        {
            return a + b + c;
        }
        static void Main(string[] args)
        {
            Program ps = new Program();
            Console.WriteLine(ps.add());
            Console.WriteLine(ps.add(5,5));
            Console.WriteLine(ps.add(5, 5, 5));
            Console.ReadLine();
        }
    }
}
