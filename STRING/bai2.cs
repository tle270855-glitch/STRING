using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STRING
{
    internal class bai2
    {
        static int xuli(ref string s)
        {
            int kq = 0;
            for (int i = 0; i < s.Length; i++) kq++;
            return kq;
        }
        public static void Main(string[] args)
        {
            string s=Console.ReadLine();
            Console.WriteLine(xuli(ref s));
        }
    }
}
