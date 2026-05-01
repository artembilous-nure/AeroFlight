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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Зчитуємо текст із поля пошуку і переводимо у нижній регістр для зручного порівняння
            string query = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Введіть пункт призначення для пошуку.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Фільтруємо список за нашими правилами
            var filteredFlights = _flights.Where(f =>
                (f.Route.ToLower().Contains(query) ||
                (!string.IsNullOrEmpty(f.Waypoints) && f.Waypoints.ToLower().Contains(query)))
                && f.FreeSeats > 0)
                .OrderBy(f => f.DepartureTime)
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
                    // Віднімаємо рівно 1 місце
                    selectedFlight.FreeSeats -= 1;
                    DataManager.SaveFlights(_flights); // Зберігаємо оновлений розклад

                    // Зберігаємо новий квиток у базу квитків
                    var tickets = DataManager.LoadTickets();
                    tickets.Add(form.GeneratedTicket);
                    DataManager.SaveTickets(tickets);

                    RefreshGrid(_flights); // Оновлюємо таблицю
                    MessageBox.Show($"Квиток на ім'я {form.GeneratedTicket.PassengerName} успішно оформлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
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