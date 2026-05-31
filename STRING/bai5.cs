using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STRING
{
    internal class bai5
    {
        static int xuli(ref string s)
        {
            int kq = 1;
            foreach (char c in s) 
            {
                if (c ==' ')      kq++; 
            }
            return kq;
        }
        public static void Main(string[]args)
        {
            string s=Console.ReadLine();
            Console.WriteLine(xuli(ref s));
        }
    }
}
