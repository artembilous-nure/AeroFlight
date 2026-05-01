using System;
using System.Collections.Generic;
using System.Text;

namespace AeroFlight
{
    public class Ticket
    {
        public string TicketId { get; set; } = Guid.NewGuid().ToString();
        public string FlightNumber { get; set; }
        public string PassengerName { get; set; }
        public int TicketCount { get; set; }
        public string SeatNumber { get; set; }
    }
}
