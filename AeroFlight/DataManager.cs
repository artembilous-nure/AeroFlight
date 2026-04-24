using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AeroFlight
{
    public static class DataManager
    {
        private const string FlightsFile = "flights.json";
        private const string TicketsFile = "tickets.json";

        // --- Робота з рейсами ---
        public static void SaveFlights(List<Flight> flights)
        {
            string json = JsonSerializer.Serialize(flights, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FlightsFile, json);
        }

        public static List<Flight> LoadFlights()
        {
            if (!File.Exists(FlightsFile)) return new List<Flight>();
            string json = File.ReadAllText(FlightsFile);
            return JsonSerializer.Deserialize<List<Flight>>(json) ?? new List<Flight>();
        }

        // --- Робота з квитками ---
        public static void SaveTickets(List<Ticket> tickets)
        {
            string json = JsonSerializer.Serialize(tickets, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(TicketsFile, json);
        }

        public static List<Ticket> LoadTickets()
        {
            if (!File.Exists(TicketsFile)) return new List<Ticket>();
            string json = File.ReadAllText(TicketsFile);
            return JsonSerializer.Deserialize<List<Ticket>>(json) ?? new List<Ticket>();
        }
    }
}