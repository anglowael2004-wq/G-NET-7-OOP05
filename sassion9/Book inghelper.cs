using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sassion9
{
    internal class Book_inghelper
    {
        public static void printall(Iprintable[] printables)
        {
            foreach (var item in printables)
            {
                item.Print();
            }
        }
    }
}
