using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_calling
{
    class Program
    {
        public void p(ref int a,out int b)
        {
            a = 90;
            b = 70;
        }
        static void Main(string[] args)
        {
            int x = 40, y = 30;
            Program ps = new Program();
            Console.WriteLine("before calling"+x + y);
            ps.p(ref x, out y);
            Console.WriteLine("after calling"+x + y);
            Console.ReadLine();
        }
    }
}
