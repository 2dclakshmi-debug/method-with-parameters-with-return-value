using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace method_with_parameters_with_return_value
{
    public class MyClass
    {
        public int sum(int x,int y)
        {
            return x + y;
        }
        public string display(string fullname,string lastname)
        {
            return fullname + lastname;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj=new MyClass();
            int result=obj.sum(1,2);
            Console.WriteLine("The return result is :"+result);
            string result1 = obj.display("Hari","Teja");
            Console.WriteLine("The return result is :" + result1);
        }
    }
}
