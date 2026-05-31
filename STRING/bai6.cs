using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STRING
{
    internal class bai6
    {
        static bool xuli(ref string x,ref string s)
        {
            if(x.Length==s.Length)
            {
                for(int i = 0; i < s.Length;i++)
                {
                    if (s[i] != x[i]) return false;
                }
                return true;
            }
            else return false;
        }
        public static void Main(string[]args)
        {
            string x = Console.ReadLine();
            string s=Console.ReadLine();
            if (xuli(ref x, ref s) == true) Console.WriteLine("giong");
            else Console.WriteLine("khong giong");
        }
    }
}
