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
                dgvPassengers.Columns["TicketCount"].Visible = false;
                dgvPassengers.Columns["FlightNumber"].Visible = false;
                dgvPassengers.Columns["SeatNumber"].Visible = true;
                dgvPassengers.Columns["SeatNumber"].HeaderText = "Місце";
                dgvPassengers.Columns["SeatNumber"].DisplayIndex = 0;
                dgvPassengers.Columns["PassengerName"].HeaderText = "ПІБ Пасажира";
                dgvPassengers.Columns["PassengerName"].DisplayIndex = 1;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvPassengers.Rows.Count == 0)
            {
                MessageBox.Show("Немає даних для експорту.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Відкриваємо діалогове вікно збереження файлу
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                sfd.Title = "Зберегти посадкову відомість";
                sfd.FileName = "BoardingPass.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Формуємо текст для файлу
                    var lines = new System.Collections.Generic.List<string>();
                    lines.Add(lblFlightInfoBoarding.Text);
                    lines.Add("--------------------------------------------------");
                    lines.Add("Список пасажирів:");

                    foreach (System.Windows.Forms.DataGridViewRow row in dgvPassengers.Rows)
                    {
                        string name = row.Cells["PassengerName"].Value.ToString();
                        string seat = row.Cells["SeatNumber"].Value.ToString();
                        lines.Add($"- Місце: {seat} | ПІБ: {name}");
                    }

                    // Зберігаємо у вибраний файл
                    System.IO.File.WriteAllLines(sfd.FileName, lines);
                    MessageBox.Show("Відомість успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}