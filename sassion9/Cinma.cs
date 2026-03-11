using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sassion9
{
    internal class Cinma
    {
        Ticket[] tickets = new Ticket[100];
        int count = 0;
        public void AddTicket(Ticket ticket)
        {
            tickets[count++] = ticket;
        }

        public void PrintTickets()
        {
            for (int i = 0; i < count; i++)
            {
                if (tickets[i] != null)
                {
                    tickets[i].Print();
                }
            }
        }
    }
}





