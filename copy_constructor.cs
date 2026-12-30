using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class program
    {
        int i;
        
    public program(int a)
        {
            i = a;

        

        Console.WriteLine("original"+i);
    }

    public program(program ob)
    {
        i = ob.i;
        Console.WriteLine("copy" + i);
    }
     static void Main(string[] args)
        {
    program obj=new program(50);
    program obj1=new program(obj);
    Console.ReadLine();
        }
    }

}