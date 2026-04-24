using System;
using System.Collections.Generic;
using System.Text;

namespace AeroFlight
{
    public class Flight
    {
        public string FlightNumber { get; set; }
        public string Route { get; set; }
        public string Waypoints { get; set; }
        public DateTime DepartureTime { get; set; }
        public string FlightDays { get; set; }
        public int TotalSeats { get; set; }
        public int FreeSeats { get; set; }

        // Метод для зручного відображення у списках
        public override string ToString()
        {
            return $"{FlightNumber} | {Route} | {DepartureTime:g} | Вільних місць: {FreeSeats}";
        }
    }
}
