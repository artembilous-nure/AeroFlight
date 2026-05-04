namespace AeroFlight
{
    partial class FlightForm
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
            txtFlightNumber = new TextBox();
            txtRoute = new TextBox();
            txtWaypoints = new TextBox();
            dtpDeparture = new DateTimePicker();
            txtDays = new TextBox();
            numTotalSeats = new NumericUpDown();
            btnOK = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)numTotalSeats).BeginInit();
            SuspendLayout();
            // 
            // txtFlightNumber
            // 
            txtFlightNumber.Location = new Point(476, 164);
            txtFlightNumber.Name = "txtFlightNumber";
            txtFlightNumber.Size = new Size(200, 39);
            txtFlightNumber.TabIndex = 0;
            // 
            // txtRoute
            // 
            txtRoute.Location = new Point(476, 230);
            txtRoute.Name = "txtRoute";
            txtRoute.Size = new Size(200, 39);
            txtRoute.TabIndex = 1;
            // 
            // txtWaypoints
            // 
            txtWaypoints.Location = new Point(476, 305);
            txtWaypoints.Name = "txtWaypoints";
            txtWaypoints.Size = new Size(200, 39);
            txtWaypoints.TabIndex = 2;
            // 
            // dtpDeparture
            // 
            dtpDeparture.CustomFormat = "HH:mm";
            dtpDeparture.Format = DateTimePickerFormat.Custom;
            dtpDeparture.Location = new Point(476, 381);
            dtpDeparture.Name = "dtpDeparture";
            dtpDeparture.ShowUpDown = true;
            dtpDeparture.Size = new Size(200, 39);
            dtpDeparture.TabIndex = 3;
            // 
            // txtDays
            // 
            txtDays.Location = new Point(476, 457);
            txtDays.Name = "txtDays";
            txtDays.Size = new Size(200, 39);
            txtDays.TabIndex = 4;
            // 
            // numTotalSeats
            // 
            numTotalSeats.Location = new Point(476, 531);
            numTotalSeats.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numTotalSeats.Name = "numTotalSeats";
            numTotalSeats.Size = new Size(240, 39);
            numTotalSeats.TabIndex = 5;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(629, 609);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(150, 46);
            btnOK.TabIndex = 6;
            btnOK.Text = "Зберегти";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(456, 609);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 46);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(310, 164);
            label1.Name = "label1";
            label1.Size = new Size(160, 32);
            label1.TabIndex = 8;
            label1.Text = "Hомер рейсу";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(346, 230);
            label2.Name = "label2";
            label2.Size = new Size(117, 32);
            label2.TabIndex = 9;
            label2.Text = "Mаршрут";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(252, 305);
            label3.Name = "label3";
            label3.Size = new Size(218, 32);
            label3.TabIndex = 10;
            label3.Text = "Проміжнi зупинки";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(252, 381);
            label4.Name = "label4";
            label4.Size = new Size(211, 32);
            label4.TabIndex = 11;
            label4.Text = "Час відправлення";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(323, 457);
            label5.Name = "label5";
            label5.Size = new Size(147, 32);
            label5.TabIndex = 12;
            label5.Text = "Дні польоту";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(293, 531);
            label6.Name = "label6";
            label6.Size = new Size(177, 32);
            label6.TabIndex = 13;
            label6.Text = "Kількiсть місць";
            // 
            // FlightForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1066, 847);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(numTotalSeats);
            Controls.Add(txtDays);
            Controls.Add(dtpDeparture);
            Controls.Add(txtWaypoints);
            Controls.Add(txtRoute);
            Controls.Add(txtFlightNumber);
            Name = "FlightForm";
            Text = "FlightForm";
            ((System.ComponentModel.ISupportInitialize)numTotalSeats).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFlightNumber;
        private TextBox txtRoute;
        private TextBox txtWaypoints;
        private DateTimePicker dtpDeparture;
        private TextBox txtDays;
        private NumericUpDown numTotalSeats;
        private Button btnOK;
        private Button btnCancel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}