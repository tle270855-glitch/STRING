using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STRING
{
    internal class bai8
    {
        public static void Main(string[]args)
        {
            string x = Console.ReadLine();
            string s = Console.ReadLine();
            if(s.Contains(x)==true)Console.WriteLine("True");
            else Console.WriteLine("False");
        }
    }
}
