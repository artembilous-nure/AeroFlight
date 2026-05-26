using System;
using System.Collections.Generic;
using System.Linq;

namespace AeroFlight
{
    /// Клас-колекція (Менеджер рейсів).
    public class FlightManager
    {
        // Наші приватні колекції
        private List<Flight> _flights;
        private List<Ticket> _tickets;

        public FlightManager()
        {
            // При створенні менеджера одразу завантажуємо дані з файлу
            _flights = DataManager.LoadFlights();
            _tickets = DataManager.LoadTickets();
        }

        // ==========================================
        // РОБОТА З РЕЙСАМИ
        // ==========================================

        /// Отримати весь список рейсів
        public List<Flight> GetAllFlights()
        {
            return _flights;
        }

        /// Перевіряє, чи існує рейс з таким номером
        public bool FlightExists(string flightNumber)
        {
            return _flights.Any(f => f.FlightNumber.Equals(flightNumber, StringComparison.OrdinalIgnoreCase));
        }

        /// Додає новий рейс у колекцію та зберігає файл
        public void AddFlight(Flight flight)
        {
            _flights.Add(flight);
            DataManager.SaveFlights(_flights);
        }

        /// Видаляє рейс із колекції та зберігає файл
        public void RemoveFlight(Flight flight)
        {
            _flights.Remove(flight);
            DataManager.SaveFlights(_flights);
        }

        /// Оновлює дані існуючого рейсу. 
        public void UpdateFlight()
        {
            DataManager.SaveFlights(_flights);
        }

        /// Здійснює пошук та сортування найближчих рейсів
        public List<Flight> SearchNearestFlights(string query, DateTime now)
        {
            return _flights.Where(f =>
                (f.Route.ToLower().Contains(query) ||
                (!string.IsNullOrEmpty(f.Waypoints) && f.Waypoints.ToLower().Contains(query)))
                && f.FreeSeats > 0)
                .OrderBy(f => GetNextDepartureDate(f, now))
                .ToList();
        }

        // ДОПОМІЖНИЙ МЕТОД ДЛЯ ПОШУКУ
        private DateTime GetNextDepartureDate(Flight flight, DateTime currentDateTime)
        {
            if (string.IsNullOrEmpty(flight.FlightDays)) return DateTime.MaxValue;

            string[] days = flight.FlightDays.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var flightDaysOfWeek = new List<DayOfWeek>();

            foreach (var d in days)
            {
                string dayLower = d.ToLower();
                if (dayLower == "mon") flightDaysOfWeek.Add(DayOfWeek.Monday);
                else if (dayLower == "tue") flightDaysOfWeek.Add(DayOfWeek.Tuesday);
                else if (dayLower == "wed") flightDaysOfWeek.Add(DayOfWeek.Wednesday);
                else if (dayLower == "thu") flightDaysOfWeek.Add(DayOfWeek.Thursday);
                else if (dayLower == "fri") flightDaysOfWeek.Add(DayOfWeek.Friday);
                else if (dayLower == "sat") flightDaysOfWeek.Add(DayOfWeek.Saturday);
                else if (dayLower == "sun") flightDaysOfWeek.Add(DayOfWeek.Sunday);
            }

            if (flightDaysOfWeek.Count == 0) return DateTime.MaxValue;

            DateTime bestDate = DateTime.MaxValue;

            foreach (var fd in flightDaysOfWeek)
            {
                int daysUntil = ((int)fd - (int)currentDateTime.DayOfWeek + 7) % 7;
                DateTime candidateDate = currentDateTime.Date.AddDays(daysUntil).Add(flight.DepartureTime.TimeOfDay);

                if (candidateDate < currentDateTime)
                {
                    candidateDate = candidateDate.AddDays(7);
                }
                
                if (candidateDate < bestDate)
                {
                    bestDate = candidateDate;
                }
            }

            return bestDate;
        }

        // ==========================================
        // РОБОТА З КВИТКАМИ 
        // ==========================================

        /// Отримати всі квитки для конкретного рейсу
        public List<Ticket> GetTicketsForFlight(string flightNumber)
        {
            return _tickets.Where(t => t.FlightNumber == flightNumber).ToList();
        }

        /// Додати нові продані квитки у колекцію та зберегти
        public void AddTickets(List<Ticket> newTickets)
        {
            _tickets.AddRange(newTickets);
            DataManager.SaveTickets(_tickets);
        }

        /// Повернути (видалити) квиток за його ID та зберегти
        public void RemoveTicket(string ticketId)
        {
            var ticketToRemove = _tickets.FirstOrDefault(t => t.TicketId == ticketId);
            if (ticketToRemove != null)
            {
                _tickets.Remove(ticketToRemove);
                DataManager.SaveTickets(_tickets);
            }
        }
    }
}