using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AeroFlight
{
    public partial class BoardingPassForm : Form
    {
        private Flight _currentFlight;

        public BoardingPassForm(Flight flight)
        {
            InitializeComponent();
            _currentFlight = flight;
            this.CancelButton = btnClose;

            // Викликаємо наш метод для початкового завантаження таблиці
            RefreshTicketsGrid();
        }

        /// Допоміжний метод для завантаження та оновлення таблиці квитків.
        private void RefreshTicketsGrid()
        {
            var allTickets = DataManager.LoadTickets();
            var flightTickets = allTickets.Where(t => t.FlightNumber == _currentFlight.FlightNumber).ToList();

            int totalSold = flightTickets.Sum(t => t.TicketCount);
            lblFlightInfoBoarding.Text = $"Рейс: {_currentFlight.FlightNumber} | Маршрут: {_currentFlight.Route}\nПродано квитків загалом: {totalSold}";

            dgvPassengers.DataSource = null;
            dgvPassengers.DataSource = flightTickets;

            if (dgvPassengers.Columns.Count > 0)
            {
                dgvPassengers.Columns["TicketId"].Visible = false;
                dgvPassengers.Columns["TicketCount"].Visible = false;
                dgvPassengers.Columns["FlightNumber"].Visible = false;

                dgvPassengers.Columns["SeatNumber"].Visible = true;
                dgvPassengers.Columns["SeatNumber"].HeaderText = "Місце";
                dgvPassengers.Columns["SeatNumber"].DisplayIndex = 0;
                dgvPassengers.Columns["SeatNumber"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

                dgvPassengers.Columns["PassengerName"].HeaderText = "ПІБ Пасажира";
                dgvPassengers.Columns["PassengerName"].DisplayIndex = 1;
                dgvPassengers.Columns["PassengerName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// Експорт усієї посадкової відомості
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvPassengers.Rows.Count == 0)
            {
                MessageBox.Show("Немає даних для експорту.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text files (*.txt)|*.txt";
                sfd.FileName = $"BoardingPass_{_currentFlight.FlightNumber}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var lines = new List<string>();
                    lines.Add(lblFlightInfoBoarding.Text);
                    lines.Add("--------------------------------------------------");
                    lines.Add("Список пасажирів:");

                    foreach (DataGridViewRow row in dgvPassengers.Rows)
                    {
                        string name = row.Cells["PassengerName"].Value.ToString();
                        string seat = row.Cells["SeatNumber"].Value.ToString();
                        lines.Add($"- Місце: {seat} | ПІБ: {name}");
                    }

                    System.IO.File.WriteAllLines(sfd.FileName, lines);
                    MessageBox.Show("Відомість успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        /// Повернення обраного квитка 
        private void btnReturnTicket_Click(object sender, EventArgs e)
        {
            if (dgvPassengers.CurrentRow == null)
            {
                MessageBox.Show("Оберіть квиток для повернення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Ticket selectedTicket = (Ticket)dgvPassengers.CurrentRow.DataBoundItem;

            DialogResult result = MessageBox.Show(
                $"Ви впевнені, що хочете повернути квиток пасажира {selectedTicket.PassengerName} (Місце: {selectedTicket.SeatNumber})?",
                "Підтвердження повернення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 1. Видаляємо квиток із бази квитків
                var allTickets = DataManager.LoadTickets();
                var ticketToRemove = allTickets.FirstOrDefault(t => t.TicketId == selectedTicket.TicketId);

                if (ticketToRemove != null)
                {
                    allTickets.Remove(ticketToRemove);
                    DataManager.SaveTickets(allTickets);
                }

                // 2. Повертаємо 1 вільне місце на рейс
                _currentFlight.FreeSeats += 1;

                // 3. Оновлюємо таблицю на формі
                RefreshTicketsGrid();
                MessageBox.Show("Квиток успішно повернуто, місце знову вільне!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary> Експорт (друк) одного обраного квитка </summary>
        private void btnExportSingleTicket_Click(object sender, EventArgs e)
        {
            if (dgvPassengers.CurrentRow == null)
            {
                MessageBox.Show("Оберіть квиток для експорту.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Ticket selectedTicket = (Ticket)dgvPassengers.CurrentRow.DataBoundItem;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text files (*.txt)|*.txt";
                // Пропонуємо ім'я файлу на основі ПІБ пасажира (замінюємо пробіли на підкреслення)
                string safeName = selectedTicket.PassengerName.Replace(" ", "_");
                sfd.FileName = $"Ticket_{_currentFlight.FlightNumber}_{safeName}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Формуємо красивий дизайн індивідуального квитка
                    var lines = new List<string>
                    {
                        "=========================================",
                        "           ПОСАДКОВИЙ ТАЛОН              ",
                        "=========================================",
                        $"Рейс:         {_currentFlight.FlightNumber}",
                        $"Маршрут:      {_currentFlight.Route}",
                        $"Час вильоту:  {_currentFlight.DepartureTime:HH:mm}",
                        "-----------------------------------------",
                        $"Пасажир:      {selectedTicket.PassengerName}",
                        $"Місце:        {selectedTicket.SeatNumber}",
                        "========================================="
                    };

                    System.IO.File.WriteAllLines(sfd.FileName, lines);
                    MessageBox.Show("Квиток успішно експортовано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}