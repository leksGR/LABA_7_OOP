namespace OOP_Laba7.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dataGridViewHouses;
        private NumericUpDown numericUpDownKey;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnEdit;
        private Label lblKey;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        /// Инициализация компонентов главной формы.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewHouses = new DataGridView();
            numericUpDownKey = new NumericUpDown();
            btnAdd = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            lblKey = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewHouses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownKey).BeginInit();
            SuspendLayout();

            // dataGridViewHouses
            dataGridViewHouses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewHouses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewHouses.Location = new Point(12, 15);
            dataGridViewHouses.Size = new Size(969, 372);
            dataGridViewHouses.TabIndex = 0;
            dataGridViewHouses.ReadOnly = true;

            // numericUpDownKey
            numericUpDownKey.Location = new Point(65, 425);
            numericUpDownKey.Maximum = 1000000;
            numericUpDownKey.Size = new Size(60, 23);
            numericUpDownKey.TabIndex = 1;

            // lblKey
            lblKey.AutoSize = true;
            lblKey.Location = new Point(12, 427);
            lblKey.Text = "Ключ";

            // btnAdd
            btnAdd.Location = new Point(150, 410);
            btnAdd.Size = new Size(150, 50);
            btnAdd.Text = "Добавить по ключу";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnDelete
            btnDelete.Location = new Point(330, 410);
            btnDelete.Size = new Size(120, 50);
            btnDelete.Text = "Удалить по ключу";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // btnEdit
            btnEdit.Location = new Point(480, 410);
            btnEdit.Size = new Size(120, 50);
            btnEdit.Text = "Редактировать по ключу";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;

            // MainForm
            ClientSize = new Size(1042, 505);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(lblKey);
            Controls.Add(numericUpDownKey);
            Controls.Add(dataGridViewHouses);
            Text = "Управление домами (MVC)";
            ((System.ComponentModel.ISupportInitialize)dataGridViewHouses).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownKey).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}