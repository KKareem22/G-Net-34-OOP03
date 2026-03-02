using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP03.Part02
{
    internal class StandardTicket:Ticket
    {
        public string SeatNumber { get; set; }
        public StandardTicket(string movieName, decimal price, string seatNumber) : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }
        public override string ToString()
        {
            return $"{base.ToString()} |Seat: {SeatNumber}";
        }
    }
}
