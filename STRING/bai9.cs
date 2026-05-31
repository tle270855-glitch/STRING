using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STRING
{
    internal class bai9
    {
        public static void Main(string[]args)
        {
            string x = Console.ReadLine();
            string s = Console.ReadLine();
            int o = s.IndexOf(x);
            if(o!=-1)
            Console.WriteLine(o);
            else Console.WriteLine("khong co");
        }
    }
}
