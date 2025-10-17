namespace marshrytizazya_hw_winforms_client
{
    partial class Form1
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
            lblStatus = new Label();
            btnSend = new Button();
            btnClear = new Button();
            lstLog = new ListBox();
            lblType = new Label();
            cmbType = new ComboBox();
            chkEmergency = new CheckBox();
            txtMessage = new TextBox();
            lblLog = new Label();
            SuspendLayout();
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(10, 10);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(251, 25);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Сервер готовий до розсилки";
            // 
            // btnSend
            // 
            btnSend.Location = new Point(10, 230);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(117, 40);
            btnSend.TabIndex = 1;
            btnSend.Text = "Відправити";
            btnSend.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(133, 230);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(117, 40);
            btnClear.TabIndex = 2;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.ItemHeight = 25;
            lstLog.Location = new Point(10, 312);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(460, 54);
            lstLog.TabIndex = 3;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(10, 40);
            lblType.Name = "lblType";
            lblType.Size = new Size(166, 25);
            lblType.TabIndex = 5;
            lblType.Text = "Тип повідомлення:";
            // 
            // cmdType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(182, 37);
            cmbType.Name = "cmdType";
            cmbType.Size = new Size(200, 33);
            cmbType.TabIndex = 6;
            // 
            // chkEmergency
            // 
            chkEmergency.AutoSize = true;
            chkEmergency.Location = new Point(388, 39);
            chkEmergency.Name = "chkEmergency";
            chkEmergency.Size = new Size(231, 29);
            chkEmergency.TabIndex = 7;
            chkEmergency.Text = "Екстрене повідомлення";
            chkEmergency.UseVisualStyleBackColor = true;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(10, 76);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(460, 150);
            txtMessage.TabIndex = 8;
            // 
            // lblLog
            // 
            lblLog.AutoSize = true;
            lblLog.Location = new Point(10, 275);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(80, 25);
            lblLog.TabIndex = 9;
            lblLog.Text = "Журнал:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(630, 386);
            Controls.Add(lblLog);
            Controls.Add(txtMessage);
            Controls.Add(chkEmergency);
            Controls.Add(cmbType);
            Controls.Add(lblType);
            Controls.Add(lstLog);
            Controls.Add(btnClear);
            Controls.Add(btnSend);
            Controls.Add(lblStatus);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStatus;
        private Button btnSend;
        private Button btnClear;
        private ListBox lstLog;
        private Label lblType;
        private ComboBox cmbType;
        private CheckBox chkEmergency;
        private TextBox txtMessage;
        private Label lblLog;
    }
}
