using System;
using System.Linq;
using System.Windows.Forms;

namespace AeroFlight
{
    public partial class BoardingPassForm : Form
    {
        public BoardingPassForm(Flight flight)
        {
            InitializeComponent();

            // Налаштування кнопок для діалогового вікна
            this.CancelButton = btnClose;

            // Завантажуємо всі квитки і фільтруємо тільки для нашого рейсу
            var allTickets = DataManager.LoadTickets();
            var flightTickets = allTickets.Where(t => t.FlightNumber == flight.FlightNumber).ToList();

            int totalSold = flightTickets.Sum(t => t.TicketCount);
            lblFlightInfoBoarding.Text = $"Рейс: {flight.FlightNumber} | Маршрут: {flight.Route}\nПродано квитків загалом: {totalSold}";

            dgvPassengers.DataSource = flightTickets;

            if (dgvPassengers.Columns.Count > 0)
            {
                // Ховаємо технічні колонки, залишаємо лише суть
                dgvPassengers.Columns["TicketId"].Visible = false;
                dgvPassengers.Columns["FlightNumber"].Visible = false;
                dgvPassengers.Columns["PassengerName"].HeaderText = "ПІБ Пасажира";
                dgvPassengers.Columns["TicketCount"].HeaderText = "Кількість місць";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {

        }
    }
}