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
            numTicketCount = new NumericUpDown();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)numTicketCount).BeginInit();
            SuspendLayout();
            // 
            // lblFlightInfo
            // 
            lblFlightInfo.AutoSize = true;
            lblFlightInfo.Location = new Point(151, 37);
            lblFlightInfo.Margin = new Padding(2, 0, 2, 0);
            lblFlightInfo.Name = "lblFlightInfo";
            lblFlightInfo.Size = new Size(71, 15);
            lblFlightInfo.TabIndex = 0;
            lblFlightInfo.Text = "lblFlightInfo";
            // 
            // txtPassengerName
            // 
            txtPassengerName.Location = new Point(151, 96);
            txtPassengerName.Margin = new Padding(2, 1, 2, 1);
            txtPassengerName.Name = "txtPassengerName";
            txtPassengerName.Size = new Size(235, 23);
            txtPassengerName.TabIndex = 1;
            // 
            // btnSell
            // 
            btnSell.Location = new Point(115, 151);
            btnSell.Margin = new Padding(2, 1, 2, 1);
            btnSell.Name = "btnSell";
            btnSell.Size = new Size(81, 22);
            btnSell.TabIndex = 3;
            btnSell.Text = "Продати";
            btnSell.UseVisualStyleBackColor = true;
            btnSell.Click += btnSell_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(31, 151);
            btnCancel.Margin = new Padding(2, 1, 2, 1);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(81, 22);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 96);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(85, 15);
            label1.TabIndex = 5;
            label1.Text = "ПІБ Пасажира";
            // 
            // numTicketCount
            // 
            numTicketCount.Location = new Point(151, 121);
            numTicketCount.Margin = new Padding(2, 1, 2, 1);
            numTicketCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTicketCount.Name = "numTicketCount";
            numTicketCount.Size = new Size(45, 23);
            numTicketCount.TabIndex = 6;
            numTicketCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 123);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(98, 15);
            label2.TabIndex = 7;
            label2.Text = "Кількість квитків";
            // 
            // TicketForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(523, 293);
            Controls.Add(label2);
            Controls.Add(numTicketCount);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSell);
            Controls.Add(txtPassengerName);
            Controls.Add(lblFlightInfo);
            Margin = new Padding(2, 1, 2, 1);
            Name = "TicketForm";
            Text = "TicketForm";
            ((System.ComponentModel.ISupportInitialize)numTicketCount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFlightInfo;
        private TextBox txtPassengerName;
        private Button btnSell;
        private Button btnCancel;
        private Label label1;
        private NumericUpDown numTicketCount;
        private Label label2;
    }
}