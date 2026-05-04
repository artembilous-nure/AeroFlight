using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AeroFlight
{
    public partial class TicketForm : Form
    {
        private Flight _selectedFlight;

        // Тепер форма віддає не один квиток, а цілий список
        public List<Ticket> GeneratedTickets { get; private set; } = new List<Ticket>();

        public TicketForm(Flight flight)
        {
            InitializeComponent();
            _selectedFlight = flight;

            this.AcceptButton = btnSell;
            this.CancelButton = btnCancel;
            btnCancel.DialogResult = DialogResult.Cancel;

            lblFlightInfo.Text = $"Рейс: {flight.FlightNumber}\nМаршрут: {flight.Route}\nВільних місць: {flight.FreeSeats}";
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassengerName.Text))
            {
                MessageBox.Show("Будь ласка, введіть ПІБ пасажира.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassengerName.Text.Any(char.IsDigit))
            {
                MessageBox.Show("ПІБ пасажира не може містити цифри.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestedCount = (int)numTicketCount.Value;

            // Перевіряємо, чи вистачить місць на всіх
            if (requestedCount > _selectedFlight.FreeSeats)
            {
                MessageBox.Show($"Недостатньо вільних місць! Доступно: {_selectedFlight.FreeSeats}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Random rnd = new Random();
            string[] letters = { "A", "B", "C", "D", "E", "F" };

            // Генеруємо стільки квитків, скільки попросив пасажир
            for (int i = 0; i < requestedCount; i++)
            {
                string randomSeat = rnd.Next(1, 31).ToString() + letters[rnd.Next(0, letters.Length)];

                GeneratedTickets.Add(new Ticket
                {
                    FlightNumber = _selectedFlight.FlightNumber,
                    PassengerName = txtPassengerName.Text.Trim(),
                    TicketCount = 1, // Кожен фізичний квиток - це 1 місце
                    SeatNumber = randomSeat
                });
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}