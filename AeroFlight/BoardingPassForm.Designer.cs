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
            ((System.ComponentModel.ISupportInitialize)dgvPassengers).BeginInit();
            SuspendLayout();
            // 
            // lblFlightInfoBoarding
            // 
            lblFlightInfoBoarding.AutoSize = true;
            lblFlightInfoBoarding.Location = new Point(253, 59);
            lblFlightInfoBoarding.Name = "lblFlightInfoBoarding";
            lblFlightInfoBoarding.Size = new Size(238, 32);
            lblFlightInfoBoarding.TabIndex = 0;
            lblFlightInfoBoarding.Text = "lblFlightInfoBoarding";
            // 
            // dgvPassengers
            // 
            dgvPassengers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPassengers.Location = new Point(253, 204);
            dgvPassengers.Name = "dgvPassengers";
            dgvPassengers.ReadOnly = true;
            dgvPassengers.RowHeadersWidth = 82;
            dgvPassengers.Size = new Size(964, 525);
            dgvPassengers.TabIndex = 1;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(253, 765);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(150, 46);
            btnClose.TabIndex = 2;
            btnClose.Text = "Закрити";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // BoardingPassForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1890, 987);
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
    }
}