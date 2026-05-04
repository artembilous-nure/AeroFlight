using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AeroFlight
{
    public partial class MainForm : Form
    {
        private List<Flight> _flights;

        public MainForm()
        {
            InitializeComponent();

            // --- НАЛАШТУВАННЯ ТАБЛИЦІ (ЗАХИСТ ВІД РЕДАГУВАННЯ) ---
            dgvFlights.ReadOnly = true; // Забороняємо пряме редагування клітинок
            dgvFlights.AllowUserToAddRows = false; // Прибираємо порожній рядок для додавання внизу
            dgvFlights.AllowUserToDeleteRows = false; // Забороняємо видалення рядків клавішею Delete
            dgvFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Виділяти одразу весь рядок (дуже зручно)
            dgvFlights.MultiSelect = false; // Забороняємо виділяти декілька рейсів одночасно
            // -----------------------------------------------------

            _flights = DataManager.LoadFlights();
            RefreshGrid(_flights);
        }

        private void RefreshGrid(List<Flight> data)
        {
            dgvFlights.DataSource = null;
            dgvFlights.DataSource = data;

            // Захист від помилок: якщо таблиця порожня, виходимо
            if (dgvFlights.Columns.Count == 0) return;

            // Налаштування назв колонок для зручності
            dgvFlights.Columns["FlightNumber"].HeaderText = "Номер";
            dgvFlights.Columns["Route"].HeaderText = "Маршрут";
            dgvFlights.Columns["Waypoints"].HeaderText = "Проміжні посадки";
            dgvFlights.Columns["DepartureTime"].HeaderText = "Час вильоту";
            dgvFlights.Columns["DepartureTime"].DefaultCellStyle.Format = "HH:mm";
            dgvFlights.Columns["FlightDays"].HeaderText = "Дні польоту";
            dgvFlights.Columns["TotalSeats"].HeaderText = "Всього місць";
            dgvFlights.Columns["FreeSeats"].HeaderText = "Вільних місць";
        }

        private void btnAddFlight_Click(object sender, EventArgs e)
        {
            using (FlightForm form = new FlightForm())
            {
                // Якщо користувач натиснув "Зберегти" і валідація пройшла успішно
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Перевірка на дублікат номера рейсу
                    if (_flights.Any(f => f.FlightNumber.Equals(form.CurrentFlight.FlightNumber, StringComparison.OrdinalIgnoreCase)))
                    {
                        MessageBox.Show("Рейс з таким номером вже існує!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _flights.Add(form.CurrentFlight);
                    DataManager.SaveFlights(_flights); // Зберігаємо у файл
                    RefreshGrid(_flights); // Оновлюємо таблицю
                }
            }
        }

        private void btnEditFlight_Click(object sender, EventArgs e)
        {
            // Перевіряємо, чи обраний хоча б один рядок у таблиці
            if (dgvFlights.CurrentRow == null)
            {
                MessageBox.Show("Будь ласка, оберіть рейс для редагування.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Отримуємо обраний об'єкт Flight
            Flight selectedFlight = (Flight)dgvFlights.CurrentRow.DataBoundItem;

            // Відкриваємо форму і передаємо їй цей рейс
            using (FlightForm form = new FlightForm(selectedFlight))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    DataManager.SaveFlights(_flights); // Перезаписуємо файл з новими даними
                    RefreshGrid(_flights); // Оновлюємо таблицю
                }
            }
        }

        private void btnDeleteFlight_Click(object sender, EventArgs e)
        {
            // Перевіряємо, чи обрав користувач якийсь рейс у таблиці
            if (dgvFlights.CurrentRow == null)
            {
                MessageBox.Show("Будь ласка, оберіть рейс для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Отримуємо обраний рейс
            Flight selectedFlight = (Flight)dgvFlights.CurrentRow.DataBoundItem;

            // Запитуємо підтвердження (діалогове вікно Так/Ні)
            DialogResult result = MessageBox.Show(
                $"Ви впевнені, що хочете видалити рейс {selectedFlight.FlightNumber}?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // Якщо користувач натиснув "Так"
            if (result == DialogResult.Yes)
            {
                _flights.Remove(selectedFlight);     // Видаляємо зі списку в пам'яті
                DataManager.SaveFlights(_flights);   // Перезаписуємо файл JSON
                RefreshGrid(_flights);               // Оновлюємо таблицю на екрані

                MessageBox.Show("Рейс успішно видалено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Допоміжний метод: вираховує РЕАЛЬНУ дату і час наступного рейсу
        private DateTime GetNextDepartureDate(Flight flight, DateTime currentDateTime)
        {
            if (string.IsNullOrEmpty(flight.FlightDays)) return DateTime.MaxValue;

            // Розбиваємо рядок "Mon, Fr" на масив
            string[] days = flight.FlightDays.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var flightDaysOfWeek = new System.Collections.Generic.List<DayOfWeek>();

            // Перетворюємо текст на системні дні тижня C#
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
                // Вираховуємо, через скільки днів настане цей день тижня
                int daysUntil = ((int)fd - (int)currentDateTime.DayOfWeek + 7) % 7;

                // Створюємо дату: сьогоднішній день + кількість днів до вильоту + час вильоту з розкладу
                DateTime candidateDate = currentDateTime.Date.AddDays(daysUntil).Add(flight.DepartureTime.TimeOfDay);

                // Якщо рейс сьогодні, але його час вже минув (наприклад, зараз 15:00, а рейс був о 10:00)
                // Значить, наступний такий рейс буде рівно через тиждень (+7 днів)
                if (candidateDate < currentDateTime)
                {
                    candidateDate = candidateDate.AddDays(7);
                }

                // Шукаємо найближчу дату з усіх доступних днів тижня
                if (candidateDate < bestDate)
                {
                    bestDate = candidateDate;
                }
            }

            return bestDate;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Зчитуємо текст із поля пошуку і переводимо у нижній регістр для зручного порівняння
            string query = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Введіть пункт призначення для пошуку.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime now = DateTime.Now;

            // Фільтруємо список за нашими правилами
            var filteredFlights = _flights.Where(f =>
                (f.Route.ToLower().Contains(query) ||
                (!string.IsNullOrEmpty(f.Waypoints) && f.Waypoints.ToLower().Contains(query)))
                && f.FreeSeats > 0)
                // Магія тут: сортуємо за реальною датою наступного вильоту!
                .OrderBy(f => GetNextDepartureDate(f, now))
                .ToList();

            // Якщо нічого не знайшли
            if (filteredFlights.Count == 0)
            {
                MessageBox.Show("За вашим запитом рейсів не знайдено або немає вільних місць.", "Результат пошуку", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Відображаємо у таблиці відфільтрований список (навіть якщо він порожній)
            RefreshGrid(filteredFlights);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();        // Очищаємо текстове поле
            RefreshGrid(_flights);    // Знову передаємо у таблицю наш ПОВНИЙ список рейсів
        }

        private void btnSellTicket_Click(object sender, EventArgs e)
        {
            if (dgvFlights.CurrentRow == null)
            {
                MessageBox.Show("Будь ласка, оберіть рейс у таблиці.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Flight selectedFlight = (Flight)dgvFlights.CurrentRow.DataBoundItem;

            // Якщо місць вже немає
            if (selectedFlight.FreeSeats <= 0)
            {
                MessageBox.Show("На цей рейс усі квитки продано!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (TicketForm form = new TicketForm(selectedFlight))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    int soldCount = form.GeneratedTickets.Count;

                    // Віднімаємо потрібну кількість місць
                    selectedFlight.FreeSeats -= soldCount;
                    DataManager.SaveFlights(_flights);

                    // Зберігаємо нові квитки у базу
                    var tickets = DataManager.LoadTickets();
                    tickets.AddRange(form.GeneratedTickets); // AddRange додає одразу весь список
                    DataManager.SaveTickets(tickets);

                    RefreshGrid(_flights);
                    MessageBox.Show($"Успішно оформлено квитків: {soldCount} на ім'я {form.GeneratedTickets[0].PassengerName}!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnBoardingPass_Click(object sender, EventArgs e)
        {
            if (dgvFlights.CurrentRow == null)
            {
                MessageBox.Show("Будь ласка, оберіть рейс у таблиці.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Flight selectedFlight = (Flight)dgvFlights.CurrentRow.DataBoundItem;

            // Відкриваємо форму з відомістю
            using (BoardingPassForm form = new BoardingPassForm(selectedFlight))
            {
                form.ShowDialog();
            }
        }
    }
}