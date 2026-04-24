namespace AeroFlight
{
    partial class TicketForm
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
            lblFlightInfo = new Label();
            txtPassengerName = new TextBox();
            btnSell = new Button();
            btnCancel = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblFlightInfo
            // 
            lblFlightInfo.AutoSize = true;
            lblFlightInfo.Location = new Point(281, 78);
            lblFlightInfo.Name = "lblFlightInfo";
            lblFlightInfo.Size = new Size(142, 32);
            lblFlightInfo.TabIndex = 0;
            lblFlightInfo.Text = "lblFlightInfo";
            // 
            // txtPassengerName
            // 
            txtPassengerName.Location = new Point(281, 188);
            txtPassengerName.Name = "txtPassengerName";
            txtPassengerName.Size = new Size(200, 39);
            txtPassengerName.TabIndex = 1;
            // 
            // btnSell
            // 
            btnSell.Location = new Point(387, 266);
            btnSell.Name = "btnSell";
            btnSell.Size = new Size(150, 46);
            btnSell.TabIndex = 3;
            btnSell.Text = "Продати";
            btnSell.UseVisualStyleBackColor = true;
            btnSell.Click += btnSell_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(231, 266);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 46);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(95, 188);
            label1.Name = "label1";
            label1.Size = new Size(168, 32);
            label1.TabIndex = 5;
            label1.Text = "ПІБ Пасажира";
            // 
            // TicketForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1778, 907);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSell);
            Controls.Add(txtPassengerName);
            Controls.Add(lblFlightInfo);
            Name = "TicketForm";
            Text = "TicketForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFlightInfo;
        private TextBox txtPassengerName;
        private Button btnSell;
        private Button btnCancel;
        private Label label1;
    }
}