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
            // 1. Валідація: перевірка порожніх обов'язкових полів
            if (string.IsNullOrWhiteSpace(txtFlightNumber.Text) ||
                string.IsNullOrWhiteSpace(txtRoute.Text) ||
                string.IsNullOrWhiteSpace(txtDays.Text))
            {
                MessageBox.Show("Будь ласка, заповніть усі обов’язкові поля (Номер, Маршрут, Дні польоту).", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Валідація: перевірка номеру рейсу
            if (!txtFlightNumber.Text.All(c => char.IsLetterOrDigit(c) || c == '-'))
            {
                MessageBox.Show("Номер рейсу може містити лише літери, цифри та дефіс (наприклад: PS-101).", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Валідація: перевірка маршруту на наявність цифр
            if (txtRoute.Text.Any(char.IsDigit))
            {
                MessageBox.Show("Маршрут має містити лише літери. Цифри у назві міста не допускаються.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Валідація: перевірка зупинок (якщо поле не порожнє, цифр там бути не повинно)
            if (!string.IsNullOrWhiteSpace(txtWaypoints.Text) && txtWaypoints.Text.Any(char.IsDigit))
            {
                MessageBox.Show("Зупинки мають містити лише літери. Цифри у назві міста не допускаються.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 5. Валідація: НОВА РОЗУМНА ПЕРЕВІРКА ДНІВ ПОЛЬОТУ
            string daysInput = txtDays.Text.Trim();
            string[] enteredDays = daysInput.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string[] validDays = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

            foreach (string day in enteredDays)
            {
                if (!validDays.Contains(day, StringComparer.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Помилка! Введіть дні тижня англійською скорочено (Mon, Tue, Wed, Thu, Fri, Sat, Sun), розділені комами або пробілами.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // 6. Валідація: перевірка кількості місць
            if (numTotalSeats.Value <= 0)
            {
                MessageBox.Show("Кількість місць має бути більшою за нуль.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                // Якщо редагуємо, коригуємо вільні місця
                int difference = (int)numTotalSeats.Value - CurrentFlight.TotalSeats;
                CurrentFlight.FreeSeats += difference;

                // Захист від мінусових значень (якщо змінили загальну кількість місць, а квитки вже продані)
                if (CurrentFlight.FreeSeats < 0) CurrentFlight.FreeSeats = 0;
            }

            // Форматуємо дні тижня красиво перед збереженням (наприклад "mon, FR" -> "Mon, Fr")
            var formattedDays = enteredDays.Select(d => char.ToUpper(d[0]) + d.Substring(1).ToLower());

            // Заповнюємо об'єкт даними з форми
            CurrentFlight.FlightNumber = txtFlightNumber.Text.Trim();
            CurrentFlight.Route = txtRoute.Text.Trim();
            CurrentFlight.Waypoints = txtWaypoints.Text.Trim();
            CurrentFlight.DepartureTime = dtpDeparture.Value; // Зберігаємо час
            CurrentFlight.FlightDays = string.Join(", ", formattedDays); // Зберігаємо красиві дні
            CurrentFlight.TotalSeats = (int)numTotalSeats.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}