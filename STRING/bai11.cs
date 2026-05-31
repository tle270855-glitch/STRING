using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STRING
{
    internal class bai11
    {
        static int xuli2(ref string x,ref string s, ref int o)
        {
            int g = 0;
            int u = o;
            for(int i=0;i<x.Length;i++) 
            {

                if (x[i] == s[u]) g++;
                else break;
                    u++;
            }
            if (g== x.Length) return u;

            else return -1;
        }
        static void xuli(ref string x,ref string s)
        {
            char[]t=new char[x.Length];
     
            int h1 = 0;
            for(int i=0;i<s.Length;i++) 
            {
                if (s[i] == x[0])
                {
                    int d=xuli2(ref x, ref s, ref i);
                    //Console.WriteLine($"{d}");
                    if (d != -1) h1++;

                }
                    
            }
            Console.WriteLine(h1);
        }
        public static void Main(string[] args)
        {
            string x = Console.ReadLine();
            string s = Console.ReadLine();
            xuli(ref x, ref s);
            
        }
    }
}
