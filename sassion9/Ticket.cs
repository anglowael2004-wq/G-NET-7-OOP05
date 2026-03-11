using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sassion9
{
    internal class Ticket: Iprintable, Ibookable
    {
        public string movie { get; set; }
      
        public bool Ibooked { get;private set; }
       public decimal price { get; set; }

        public void Book()
        {
            if(Ibooked) Console.WriteLine("ready book");
            else Ibooked = true;
        }
        public void Cancel()
        {
           if(Ibooked) Console.WriteLine("cannot cansel");
              else Ibooked = false;

        }
        public void Print()
        {
            Console.WriteLine($"ticket:|{movie}|{Ibooked}|{price}");

        }
        public Ticket(string movie, decimal price)
        {
            this.movie = movie;
            this.price = price;
            Ibooked = false;
        }
        public object Clone()
        {
            return new Ticket(this.movie, this.price);
        }


    }
}
