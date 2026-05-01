using System;
using System.Linq;
using System.Windows.Forms;

namespace AeroFlight
{
    public partial class TicketForm : Form
    {
        private Flight _selectedFlight;
        public Ticket GeneratedTicket { get; private set; }

        public TicketForm(Flight flight)
        {
            InitializeComponent();
            _selectedFlight = flight;

            // Налаштування кнопок
            this.AcceptButton = btnSell;
            this.CancelButton = btnCancel;
            btnCancel.DialogResult = DialogResult.Cancel;

            // Виводимо інформацію про рейс (тепер без вибору кількості)
            lblFlightInfo.Text = $"Рейс: {flight.FlightNumber}\nМаршрут: {flight.Route}\nВільних місць: {flight.FreeSeats}";
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            // Валідація: чи введено ім'я
            if (string.IsNullOrWhiteSpace(txtPassengerName.Text))
            {
                MessageBox.Show("Будь ласка, введіть ПІБ пасажира.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Валідація: ПІБ має містити лише літери, пробіли або дефіс
            if (txtPassengerName.Text.Any(char.IsDigit))
            {
                MessageBox.Show("ПІБ пасажира не може містити цифри.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Головна перевірка: чи є хоча б одне місце
            if (_selectedFlight.FreeSeats < 1)
            {
                MessageBox.Show("Немає вільних місць на цей рейс!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Random rnd = new Random();
            string[] letters = { "A", "B", "C", "D", "E", "F" };
            string randomSeat = rnd.Next(1, 31).ToString() + letters[rnd.Next(0, letters.Length)];


            // Створюємо квиток (строго 1 штука на людину)
            GeneratedTicket = new Ticket
            {
                FlightNumber = _selectedFlight.FlightNumber,
                PassengerName = txtPassengerName.Text.Trim(),
                TicketCount = 1,
                SeatNumber = randomSeat
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}