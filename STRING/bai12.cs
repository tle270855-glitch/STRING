using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STRING
{
    internal class bai12
    {
        static void xuli(ref string x,ref string s)
        {
            
            int o = s.IndexOf(x);
            string s2 = "";
            for (int i = 0; i <= o - 1; i++) s2 += s[i];
            for(int i=0;i<x.Length;i++) { s2 += x[i]; }
            for(int i = o;i<s.Length;i++)
            {
                s2 += s[i];
            }
            Console.Write(s2);

        }
        public static void Main(string[]args)
        {
            string x=Console.ReadLine();
            string s=Console.ReadLine();
            xuli(ref x, ref s);
        }
    }
}
