namespace OOP_Laba7.Forms
{
    /// <summary>
    /// Код конструктора формы приветствия.
    /// </summary>
    partial class WelcomeForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnContinue;
        private Label lblWelcome;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        /// Инициализация компонентов формы.
        /// </summary>
        private void InitializeComponent()
        {
            btnContinue = new Button();
            lblWelcome = new Label();
            SuspendLayout();

            // btnContinue
            btnContinue.Location = new Point(100, 100);
            btnContinue.Size = new Size(150, 40);
            btnContinue.Text = "Продолжить";
            btnContinue.UseVisualStyleBackColor = true;
            btnContinue.Click += btnContinue_Click;

            // lblWelcome
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.Location = new Point(60, 30);
            lblWelcome.Text = "Добро пожаловать!";

            // WelcomeForm
            ClientSize = new Size(334, 211);
            Controls.Add(lblWelcome);
            Controls.Add(btnContinue);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Text = "Приветствие";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}