namespace OOP_Laba7.Forms
{
    partial class EditForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtStreet, txtCity, txtYear, txtApartments, txtValue, txtArea, txtFloors;
        private Button btnSave, btnCancel;
        private Label lblStreet, lblCity, lblYear, lblApartments, lblValue, lblArea, lblFloors;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtStreet = new TextBox();
            txtCity = new TextBox();
            txtYear = new TextBox();
            txtApartments = new TextBox();
            txtValue = new TextBox();
            txtArea = new TextBox();
            txtFloors = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblStreet = new Label();
            lblCity = new Label();
            lblYear = new Label();
            lblApartments = new Label();
            lblValue = new Label();
            lblArea = new Label();
            lblFloors = new Label();
            SuspendLayout();

            // Поля ввода
            txtStreet.Location = new Point(120, 12); txtStreet.Size = new Size(180, 23);
            txtCity.Location = new Point(120, 42); txtCity.Size = new Size(180, 23);
            txtYear.Location = new Point(120, 72); txtYear.Size = new Size(180, 23);
            txtApartments.Location = new Point(120, 102); txtApartments.Size = new Size(180, 23);
            txtValue.Location = new Point(120, 132); txtValue.Size = new Size(180, 23);
            txtArea.Location = new Point(120, 162); txtArea.Size = new Size(180, 23);
            txtFloors.Location = new Point(120, 192); txtFloors.Size = new Size(180, 23);

            // Метки
            lblStreet.Text = "Улица:"; lblStreet.Location = new Point(10, 15);
            lblCity.Text = "Город:"; lblCity.Location = new Point(10, 45);
            lblYear.Text = "Год:"; lblYear.Location = new Point(10, 75);
            lblApartments.Text = "Квартир:"; lblApartments.Location = new Point(10, 105);
            lblValue.Text = "Стоимость:"; lblValue.Location = new Point(10, 135);
            lblArea.Text = "Площадь:"; lblArea.Location = new Point(10, 165);
            lblFloors.Text = "Этажей:"; lblFloors.Location = new Point(10, 195);

            // Кнопки
            btnSave.Location = new Point(60, 240); btnSave.Size = new Size(100, 35); btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click;
            btnCancel.Location = new Point(180, 240); btnCancel.Size = new Size(100, 35); btnCancel.Text = "Отмена";
            btnCancel.Click += btnCancel_Click;

            // Форма
            ClientSize = new Size(320, 300);
            Text = "Редактирование дома";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Controls.Add(lblStreet); Controls.Add(txtStreet);
            Controls.Add(lblCity); Controls.Add(txtCity);
            Controls.Add(lblYear); Controls.Add(txtYear);
            Controls.Add(lblApartments); Controls.Add(txtApartments);
            Controls.Add(lblValue); Controls.Add(txtValue);
            Controls.Add(lblArea); Controls.Add(txtArea);
            Controls.Add(lblFloors); Controls.Add(txtFloors);
            Controls.Add(btnSave); Controls.Add(btnCancel);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}