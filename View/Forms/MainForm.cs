using OOP_Laba7.Controller;
using OOP_Laba7.DTO;
using OOP_Laba7.Utils;

namespace OOP_Laba7.Forms
{
    /// <summary>
    /// Главная форма приложения для управления коллекцией домов.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly HouseController _controller;

        /// <summary>
        /// Конструктор главной формы.
        /// </summary>
        /// <param name="controller">Контроллер, обеспечивающий взаимодействие с моделью.</param>
        public MainForm(HouseController controller)
        {
            InitializeComponent();
            _controller = controller;
            RefreshGrid();
        }


        /// <summary>
        /// Обновляет отображение данных в DataGridView, получая актуальный список домов через контроллер.
        /// </summary>
        private void RefreshGrid()
        {
            dataGridViewHouses.Rows.Clear();
            dataGridViewHouses.Columns.Clear();

            // Добавление столбцов (только если их нет)
            if (dataGridViewHouses.Columns.Count == 0)
            {
                dataGridViewHouses.Columns.Add("Key", "Ключ");
                dataGridViewHouses.Columns.Add("Street", "Улица");
                dataGridViewHouses.Columns.Add("City", "Город");
                dataGridViewHouses.Columns.Add("Year", "Год постройки");
                dataGridViewHouses.Columns.Add("Apartments", "Квартиры");
                dataGridViewHouses.Columns.Add("Value", "Стоимость");
                dataGridViewHouses.Columns.Add("Area", "Площадь");
                dataGridViewHouses.Columns.Add("Floors", "Этажи");
            }

            var houses = _controller.GetAllHouses();
            foreach (var house in houses)
            {
                dataGridViewHouses.Rows.Add(
                    house.Key,
                    house.Street,
                    house.City,
                    house.YearBuilt,
                    house.ApartmentsCount,
                    house.FormattedValue,
                    house.FormattedArea,
                    house.FloorsCount
                );
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Добавить по ключу". Генерирует случайный дом и добавляет его в коллекцию.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int key = (int)numericUpDownKey.Value;
                if (_controller.ContainsKey(key))
                {
                    MessageBox.Show($"Ключ {key} уже существует. Выберите другой ключ.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _controller.AddRandomHouse(key);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                ExceptionHandler.MessageBox(this.Handle, ex.Message, "Ошибка", 0x10);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Удалить по ключу".
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int key = (int)numericUpDownKey.Value;
                if (!_controller.ContainsKey(key))
                {
                    MessageBox.Show($"Ключ {key} не найден.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _controller.DeleteHouse(key);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                ExceptionHandler.MessageBox(this.Handle, ex.Message, "Ошибка", 0x10);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Редактировать по ключу". Открывает форму редактирования выбранного дома.
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                int key = (int)numericUpDownKey.Value;
                var houseDto = _controller.GetHouseByKey(key);
                if (houseDto == null)
                {
                    MessageBox.Show($"Ключ {key} не найден.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var editForm = new EditForm(houseDto, _controller);
                editForm.ShowDialog();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                ExceptionHandler.MessageBox(this.Handle, ex.Message, "Ошибка", 0x10);
            }
        }
    }
}