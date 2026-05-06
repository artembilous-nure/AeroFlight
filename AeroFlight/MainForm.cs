using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AeroFlight
{
    public partial class MainForm : Form
    {
        // Замість списку рейсів, тепер форма має свій Менеджер
        private FlightManager _manager;

        public MainForm()
        {
            InitializeComponent();

            // Налаштування таблиці (залишається без змін)
            dgvFlights.ReadOnly = true;
            dgvFlights.AllowUserToAddRows = false;
            dgvFlights.AllowUserToDeleteRows = false;
            dgvFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFlights.MultiSelect = false;

            // Ініціалізуємо наш клас-колекцію
            _manager = new FlightManager();

            // Відображаємо всі рейси
            RefreshGrid(_manager.GetAllFlights());
        }

        private void RefreshGrid(List<Flight> data)
        {
            dgvFlights.DataSource = null;
            dgvFlights.DataSource = data;

            if (dgvFlights.Columns.Count == 0) return;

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
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Логіка перевірки та додавання делегована менеджеру
                    if (_manager.FlightExists(form.CurrentFlight.FlightNumber))
                    {
                        MessageBox.Show("Рейс з таким номером вже існує!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _manager.AddFlight(form.CurrentFlight);
                    RefreshGrid(_manager.GetAllFlights());
                }
            }
        }

        private void btnEditFlight_Click(object sender, EventArgs e)
        {
            if (dgvFlights.CurrentRow == null)
            {
                MessageBox.Show("Будь ласка, оберіть рейс для редагування.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Flight selectedFlight = (Flight)dgvFlights.CurrentRow.DataBoundItem;

            using (FlightForm form = new FlightForm(selectedFlight))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Менеджер сам знає, як оновити файл
                    _manager.UpdateFlight();
                    RefreshGrid(_manager.GetAllFlights());
                }
            }
        }

        private void btnDeleteFlight_Click(object sender, EventArgs e)
        {
            if (dgvFlights.CurrentRow == null)
            {
                MessageBox.Show("Будь ласка, оберіть рейс для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Flight selectedFlight = (Flight)dgvFlights.CurrentRow.DataBoundItem;

            DialogResult result = MessageBox.Show(
                $"Ви впевнені, що хочете видалити рейс {selectedFlight.FlightNumber}?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _manager.RemoveFlight(selectedFlight);
                RefreshGrid(_manager.GetAllFlights());
                MessageBox.Show("Рейс успішно видалено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Введіть пункт призначення для пошуку.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime now = DateTime.Now;

            // Звертаємося до менеджера за результатами пошуку
            var filteredFlights = _manager.SearchNearestFlights(query, now);

            if (filteredFlights.Count == 0)
            {
                MessageBox.Show("За вашим запитом рейсів не знайдено або немає вільних місць.", "Результат пошуку", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            RefreshGrid(filteredFlights);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            RefreshGrid(_manager.GetAllFlights());
        }

        private void btnSellTicket_Click(object sender, EventArgs e)
        {
            if (dgvFlights.CurrentRow == null)
            {
                MessageBox.Show("Будь ласка, оберіть рейс у таблиці.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Flight selectedFlight = (Flight)dgvFlights.CurrentRow.DataBoundItem;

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

                    selectedFlight.FreeSeats -= soldCount;
                    _manager.UpdateFlight(); // Зберігаємо зміну вільних місць через менеджера

                    var tickets = DataManager.LoadTickets();
                    tickets.AddRange(form.GeneratedTickets);
                    DataManager.SaveTickets(tickets);

                    RefreshGrid(_manager.GetAllFlights());
                    MessageBox.Show($"Успішно оформлено квитків: {soldCount} на ім'я {form.GeneratedTickets[0].PassengerName}!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnBoardingPass_Click(object sender, EventArgs e)
        {
            // Цей метод залишається без змін (див. свій попередній код)
            if (dgvFlights.CurrentRow == null)
            {
                MessageBox.Show("Будь ласка, оберіть рейс у таблиці.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Flight selectedFlight = (Flight)dgvFlights.CurrentRow.DataBoundItem;

            using (BoardingPassForm form = new BoardingPassForm(selectedFlight))
            {
                form.ShowDialog();
                _manager.UpdateFlight();
                RefreshGrid(_manager.GetAllFlights());
            }
        }
    }
}