using System;
using System.Linq;
using System.Windows.Forms;

namespace AeroFlight
{
    public partial class FlightForm : Form
    {
        // Властивість, яка буде зберігати готовий рейс після заповнення
        public Flight CurrentFlight { get; private set; }

        // Конструктор форми. Якщо передати сюди існуючий рейс, форма відкриється для редагування
        public FlightForm(Flight flight = null)
        {
            InitializeComponent();

            // Налаштування кнопок для діалогового вікна
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
            btnCancel.DialogResult = DialogResult.Cancel;

            if (flight != null)
            {
                CurrentFlight = flight;
                txtFlightNumber.Text = flight.FlightNumber;
                txtFlightNumber.Enabled = false; // Забороняємо змінювати номер існуючого рейсу
                txtRoute.Text = flight.Route;
                txtWaypoints.Text = flight.Waypoints;
                dtpDeparture.Value = flight.DepartureTime;
                txtDays.Text = flight.FlightDays;
                numTotalSeats.Value = flight.TotalSeats;
            }
        }

        // Обробник натискання кнопки "Зберегти"
        private void btnOK_Click(object sender, EventArgs e)
        {
            // Валідація: перевірка номеру рейсу (дозволяємо лише букви, цифри та дефіс)
            if (!txtFlightNumber.Text.All(c => char.IsLetterOrDigit(c) || c == '-'))
            {
                MessageBox.Show("Номер рейсу може містити лише літери, цифри та дефіс (наприклад: PS-101).", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Валідація: перевірка порожніх полів
            if (string.IsNullOrWhiteSpace(txtFlightNumber.Text) || string.IsNullOrWhiteSpace(txtRoute.Text))
            {
                MessageBox.Show("Будь ласка, заповніть усі обов’язкові поля (Номер та Маршрут).", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Валідація: перевірка маршруту на наявність цифр
            if (txtRoute.Text.Any(char.IsDigit))
            {
                MessageBox.Show("Маршрут має містити лише літери. Цифри у назві міста не допускаються.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Валідація: перевірка зупинок на наявність цифр
            if (txtWaypoints.Text.Any(char.IsDigit))
            {
                MessageBox.Show("Зупинки мають містити лише літери. Цифри у назві міста не допускаються.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Валідація: перевірка днів польоту на наявність цифр
            if (txtDays.Text.Any(char.IsDigit))
            {
                MessageBox.Show("Поле «Дні польоту» має містити лише літери (наприклад: Пн, Ср, Пт). Цифри не допускаються.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Валідація: перевірка кількості місць
            if (numTotalSeats.Value <= 0)
            {
                MessageBox.Show("Кількість місць має бути більшою за нуль.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Валідація: перевірка часу
            if (dtpDeparture.Value < DateTime.Now && CurrentFlight == null)
            {
                MessageBox.Show("Час відправлення не може бути у минулому.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Якщо створюємо новий рейс
            if (CurrentFlight == null)
            {
                CurrentFlight = new Flight();
                CurrentFlight.FreeSeats = (int)numTotalSeats.Value; // При створенні всі місця вільні
            }
            else
            {
                // Якщо редагуємо, коригуємо вільні місця, якщо змінилася загальна місткість
                int difference = (int)numTotalSeats.Value - CurrentFlight.TotalSeats;
                CurrentFlight.FreeSeats += difference;
            }

            // Заповнюємо об'єкт даними з форми
            CurrentFlight.FlightNumber = txtFlightNumber.Text.Trim();
            CurrentFlight.Route = txtRoute.Text.Trim();
            CurrentFlight.Waypoints = txtWaypoints.Text.Trim();
            CurrentFlight.DepartureTime = dtpDeparture.Value;
            CurrentFlight.FlightDays = txtDays.Text.Trim();
            CurrentFlight.TotalSeats = (int)numTotalSeats.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}