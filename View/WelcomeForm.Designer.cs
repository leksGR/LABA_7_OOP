namespace OOP_Laba7.Forms
{
    partial class WelcomeForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnConsole;
        private Button btnWinForms;
        private Button btnExit;
        private Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnConsole = new Button();
            btnWinForms = new Button();
            btnExit = new Button();
            lblTitle = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnConsole
            // 
            btnConsole.Location = new Point(117, 186);
            btnConsole.Name = "btnConsole";
            btnConsole.Size = new Size(120, 40);
            btnConsole.TabIndex = 1;
            btnConsole.Text = "Консоль";
            btnConsole.UseVisualStyleBackColor = true;
            btnConsole.Click += btnConsole_Click;
            // 
            // btnWinForms
            // 
            btnWinForms.Location = new Point(358, 186);
            btnWinForms.Name = "btnWinForms";
            btnWinForms.Size = new Size(150, 40);
            btnWinForms.TabIndex = 2;
            btnWinForms.Text = "Форма";
            btnWinForms.UseVisualStyleBackColor = true;
            btnWinForms.Click += btnWinForms_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(247, 267);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 35);
            btnExit.TabIndex = 3;
            btnExit.Text = "Выход";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(59, 58);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(530, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Лабараторная работа № 7. Бригада 14";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(141, 119);
            label1.Name = "label1";
            label1.Size = new Size(332, 32);
            label1.TabIndex = 4;
            label1.Text = "Медведев Коноплева 24ВП1";
            // 
            // WelcomeForm
            // 
            ClientSize = new Size(631, 334);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Controls.Add(btnConsole);
            Controls.Add(btnWinForms);
            Controls.Add(btnExit);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "WelcomeForm";
            Text = "FirstForm";
            ResumeLayout(false);
            PerformLayout();
        }
        private Label label1;
    }
}