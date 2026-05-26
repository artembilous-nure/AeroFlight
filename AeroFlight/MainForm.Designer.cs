namespace AeroFlight
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvFlights = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClear = new Button();
            btnAddFlight = new Button();
            btnEditFlight = new Button();
            btnDeleteFlight = new Button();
            btnSellTicket = new Button();
            btnBoardingPass = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFlights).BeginInit();
            SuspendLayout();
            // 
            // dgvFlights
            // 
            dgvFlights.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFlights.Location = new Point(39, 58);
            dgvFlights.Margin = new Padding(2, 1, 2, 1);
            dgvFlights.Name = "dgvFlights";
            dgvFlights.RowHeadersWidth = 82;
            dgvFlights.Size = new Size(859, 308);
            dgvFlights.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(39, 28);
            txtSearch.Margin = new Padding(2, 1, 2, 1);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(232, 23);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(284, 26);
            btnSearch.Margin = new Padding(2, 1, 2, 1);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(81, 22);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Пошук";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(376, 26);
            btnClear.Margin = new Padding(2, 1, 2, 1);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(81, 22);
            btnClear.TabIndex = 3;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnAddFlight
            // 
            btnAddFlight.Location = new Point(499, 375);
            btnAddFlight.Margin = new Padding(2, 1, 2, 1);
            btnAddFlight.Name = "btnAddFlight";
            btnAddFlight.Size = new Size(112, 22);
            btnAddFlight.TabIndex = 4;
            btnAddFlight.Text = "Додати рейс";
            btnAddFlight.UseVisualStyleBackColor = true;
            btnAddFlight.Click += btnAddFlight_Click;
            // 
            // btnEditFlight
            // 
            btnEditFlight.Location = new Point(415, 375);
            btnEditFlight.Margin = new Padding(2, 1, 2, 1);
            btnEditFlight.Name = "btnEditFlight";
            btnEditFlight.Size = new Size(81, 22);
            btnEditFlight.TabIndex = 5;
            btnEditFlight.Text = "Редагувати";
            btnEditFlight.UseVisualStyleBackColor = true;
            btnEditFlight.Click += btnEditFlight_Click;
            // 
            // btnDeleteFlight
            // 
            btnDeleteFlight.Location = new Point(331, 375);
            btnDeleteFlight.Margin = new Padding(2, 1, 2, 1);
            btnDeleteFlight.Name = "btnDeleteFlight";
            btnDeleteFlight.Size = new Size(81, 22);
            btnDeleteFlight.TabIndex = 6;
            btnDeleteFlight.Text = "Видалити";
            btnDeleteFlight.UseVisualStyleBackColor = true;
            btnDeleteFlight.Click += btnDeleteFlight_Click;
            // 
            // btnSellTicket
            // 
            btnSellTicket.Location = new Point(909, 166);
            btnSellTicket.Margin = new Padding(2, 1, 2, 1);
            btnSellTicket.Name = "btnSellTicket";
            btnSellTicket.Size = new Size(135, 22);
            btnSellTicket.TabIndex = 7;
            btnSellTicket.Text = "Оформити квиток";
            btnSellTicket.UseVisualStyleBackColor = true;
            btnSellTicket.Click += btnSellTicket_Click;
            // 
            // btnBoardingPass
            // 
            btnBoardingPass.Location = new Point(909, 205);
            btnBoardingPass.Margin = new Padding(2, 1, 2, 1);
            btnBoardingPass.Name = "btnBoardingPass";
            btnBoardingPass.Size = new Size(142, 22);
            btnBoardingPass.TabIndex = 8;
            btnBoardingPass.Text = "Посадкова відомість";
            btnBoardingPass.UseVisualStyleBackColor = true;
            btnBoardingPass.Click += btnBoardingPass_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1077, 446);
            Controls.Add(btnBoardingPass);
            Controls.Add(btnSellTicket);
            Controls.Add(btnDeleteFlight);
            Controls.Add(btnEditFlight);
            Controls.Add(btnAddFlight);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvFlights);
            Margin = new Padding(2, 1, 2, 1);
            Name = "MainForm";
            Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)dgvFlights).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvFlights;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClear;
        private Button btnAddFlight;
        private Button btnEditFlight;
        private Button btnDeleteFlight;
        private Button btnSellTicket;
        private Button btnBoardingPass;
    }
}
