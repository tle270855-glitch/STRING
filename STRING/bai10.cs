using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STRING
{
    internal class bai10
    {
        static void test(ref string s)
        {
            if ((int)s[0] < 97) Console.WriteLine("chu hoa");
            else Console.WriteLine("chu thuong");
        }
        public static void Main(string[]args)
        {
            string s = Console.ReadLine();
            if (int.TryParse(s,out int kq)) Console.WriteLine("Khong hop le");
            else test(ref s);
        }
    }
}
