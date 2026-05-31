using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STRING
{
    internal class bai4
    {
        static void xuli(ref string s)
        {

            char[]x=s.ToCharArray();
            Array.Reverse(x);
            foreach(char c in x) { Console.WriteLine(c); }
           
        }
        public static void Main(string[]args)
        {
            string s=Console.ReadLine();
            xuli(ref s);
        }
    }
}
