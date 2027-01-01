using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_data_member
{
    class program
    {
        static int count;
        public program()
        {
            count++;
        }

        static void Main(string[] args)
        {
            program ps = new program();
            program ps1 = new program();
            program ps2 = new program();
            Console.WriteLine(program.count);
            Console.ReadLine();
        }

    }
}
