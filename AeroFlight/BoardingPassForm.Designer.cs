namespace AeroFlight
{
    partial class BoardingPassForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFlightInfoBoarding = new Label();
            dgvPassengers = new DataGridView();
            btnClose = new Button();
            btnExport = new Button();
            btnExportSingleTicket = new Button();
            btnReturnTicket = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPassengers).BeginInit();
            SuspendLayout();
            // 
            // lblFlightInfoBoarding
            // 
            lblFlightInfoBoarding.AutoSize = true;
            lblFlightInfoBoarding.Location = new Point(127, 74);
            lblFlightInfoBoarding.Name = "lblFlightInfoBoarding";
            lblFlightInfoBoarding.Size = new Size(238, 32);
            lblFlightInfoBoarding.TabIndex = 0;
            lblFlightInfoBoarding.Text = "lblFlightInfoBoarding";
            // 
            // dgvPassengers
            // 
            dgvPassengers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPassengers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPassengers.Location = new Point(127, 155);
            dgvPassengers.Name = "dgvPassengers";
            dgvPassengers.ReadOnly = true;
            dgvPassengers.RowHeadersWidth = 82;
            dgvPassengers.Size = new Size(1068, 525);
            dgvPassengers.TabIndex = 1;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(127, 715);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(150, 46);
            btnClose.TabIndex = 2;
            btnClose.Text = "Закрити";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(810, 715);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(385, 46);
            btnExport.TabIndex = 3;
            btnExport.Text = "Експортувати відомість у .txt";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnExportSingleTicket
            // 
            btnExportSingleTicket.Location = new Point(1201, 361);
            btnExportSingleTicket.Name = "btnExportSingleTicket";
            btnExportSingleTicket.Size = new Size(196, 46);
            btnExportSingleTicket.TabIndex = 4;
            btnExportSingleTicket.Text = "Друк квитка";
            btnExportSingleTicket.UseVisualStyleBackColor = true;
            btnExportSingleTicket.Click += btnExportSingleTicket_Click;
            // 
            // btnReturnTicket
            // 
            btnReturnTicket.Location = new Point(1201, 425);
            btnReturnTicket.Name = "btnReturnTicket";
            btnReturnTicket.Size = new Size(230, 46);
            btnReturnTicket.TabIndex = 5;
            btnReturnTicket.Text = "Повернути квиток";
            btnReturnTicket.UseVisualStyleBackColor = true;
            btnReturnTicket.Click += btnReturnTicket_Click;
            // 
            // BoardingPassForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1443, 883);
            Controls.Add(btnReturnTicket);
            Controls.Add(btnExportSingleTicket);
            Controls.Add(btnExport);
            Controls.Add(btnClose);
            Controls.Add(dgvPassengers);
            Controls.Add(lblFlightInfoBoarding);
            Name = "BoardingPassForm";
            Text = "BoardingPassForm";
            ((System.ComponentModel.ISupportInitialize)dgvPassengers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFlightInfoBoarding;
        private DataGridView dgvPassengers;
        private Button btnClose;
        private Button btnExport;
        private Button btnExportSingleTicket;
        private Button btnReturnTicket;
    }
}