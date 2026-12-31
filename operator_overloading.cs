using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace operator_overloading_2
{
    class Program
    {
        int a,b;
        public Program(int a1, int b1)
        {
            a = a1;
            b = b1;
        }
        public static Program operator  -(Program ps)
        {
            ps.a = ps.a;
            ps.b = -ps.b;
            return ps;
        }
        public void display()
        {
            Console.WriteLine("A=" + a);
            Console.WriteLine("B=" + b);

        }
        static void Main(string[] args)
        {
            Program obj = new Program(80, 20);
            obj = -obj;
            obj.display();
            Console.ReadLine();
        }
    }
}

        
    

