using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STRING
{
    internal class bai7
    {
        static int xuli(ref string s)
        {
            int kq = 0;
            foreach (char x in s) if (x == 'o' || x == 'e' || x == 'u' || x == 'a' || x == 'i') kq++;
            return kq;
        }
        public static void Main(string[]args)
        {
            string s=Console.ReadLine();
            Console.WriteLine(xuli(ref s)+"\t");
        }
    }
}
