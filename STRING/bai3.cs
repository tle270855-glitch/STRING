using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STRING
{
    internal class bai3
    {
        static void xuli(ref string s)
        {
            foreach(char i in s) { Console.Write(i+"\t"); }
        }
        public static void Main(string[]args)
        {
            string s= Console.ReadLine();
            xuli(ref s);
        }
    }
}
