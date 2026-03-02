using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP03.Part02
{
    internal class Cinema
    {
        private Projector _Projector =new Projector();

        private Ticket[] _tickets =new Ticket[20];
        public Ticket this [int index]
        {
            get
            {
                if(index >=0 && index <_tickets.Length)
                    return _tickets[index];
                  return null;
            }
            set
            {
                if(index >=0 && index < _tickets.Length)
                    _tickets[index] = value;
            }
        }
        public void AddTicket(Ticket t)
        {
            for(int i=0;i<_tickets.Length;i++)
            {
                if (_tickets[i]==null)
                {
                    _tickets[i] = t;
                    return;
                }
            }
            Console.WriteLine("Cinema is Full!");
        }
        public void PrintAllTickets()
        {
            Console.WriteLine("=======Print All=======");
            foreach (var ticket in _tickets)
            {
                if(ticket !=null)
                    Console.WriteLine(ticket);
            }
        }
        public void OpenCinema()
        {
            Console.WriteLine("=======Cinema Open=======");
            _Projector.TurnOn();
        }

        public void CloseCinema()
        {
            Console.WriteLine("=======Cinema Closed=======");
            _Projector.TurnOff();
        }



    }
}
