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
            // 
            // dataGridViewHouses
            // 
            dataGridViewHouses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewHouses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewHouses.Location = new Point(12, 15);
            dataGridViewHouses.Name = "dataGridViewHouses";
            dataGridViewHouses.ReadOnly = true;
            dataGridViewHouses.RowHeadersWidth = 51;
            dataGridViewHouses.Size = new Size(969, 372);
            dataGridViewHouses.TabIndex = 0;
            // 
            // numericUpDownKey
            // 
            numericUpDownKey.Location = new Point(65, 425);
            numericUpDownKey.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownKey.Name = "numericUpDownKey";
            numericUpDownKey.Size = new Size(60, 27);
            numericUpDownKey.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(150, 410);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 50);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Добавить по ключу";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(330, 410);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 50);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Удалить по ключу";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(480, 410);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 50);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "Редактировать по ключу";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // lblKey
            // 
            lblKey.AutoSize = true;
            lblKey.Location = new Point(12, 427);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(46, 20);
            lblKey.TabIndex = 3;
            lblKey.Text = "Ключ";
            // 
            // MainForm
            // 
            ClientSize = new Size(1042, 505);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(lblKey);
            Controls.Add(numericUpDownKey);
            Controls.Add(dataGridViewHouses);
            Name = "MainForm";
            Text = "Управление домами ";
            ((System.ComponentModel.ISupportInitialize)dataGridViewHouses).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownKey).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}