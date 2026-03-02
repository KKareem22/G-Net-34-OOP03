using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP03.Part02
{
    internal class Ticket
    {
        private string _movieName;
        private decimal _price;
        public int TicketId { get; }
        private static int TicketCounter = 0;

        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;
            TicketCounter++;
            TicketId = TicketCounter;
        }

        public string MovieName
        {
            get { return _movieName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _movieName = value;
            }
        }
        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value > 0)
                    _price = value;
            }
        }
        public virtual decimal PriceAfterTax => Price * 1.14m;
        public override string ToString()
        {
            return $"Ticket #{TicketId}|Movie: {MovieName}| Price: {Price:F2} EGP| After Tax: {PriceAfterTax:F2} EGP";
        }
        public static int GetTotalTickets() => TicketCounter;

    }
}
