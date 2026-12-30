using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace constructor_overloadilng
{
    class employee
    {
        int age;
        string name;
        public employee()
        {
            age = 10;
            name = "uknown";

        }
        public employee(string n1)
        {
            age = 10;
            this.name = n1;
        }
        public employee(string n1,int a)
        {
           this.age = a;
            this.name = n1;
        }
        public void display()
        {
            Console.WriteLine("name==" + name + ".Age==" + age);
        }
        class demo
        {


            static void Main(string[] args)
            {
                employee e1 = new employee();
                employee e2 = new employee("jeet");
                employee e3 = new employee("new",100);

                e1.display();
                e2.display();
                e3.display();
                Console.ReadLine();

            }
        }
    }
}