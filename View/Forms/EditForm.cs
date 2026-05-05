using OOP_Laba7.Controller;
using OOP_Laba7.DTO;
using OOP_Laba7.Utils;

namespace OOP_Laba7.Forms
{
    /// <summary>
    /// Форма для редактирования данных дома.
    /// </summary>
    public partial class EditForm : Form
    {
        private readonly HouseController _controller;
        private readonly HouseDTO _original;

        /// <summary>
        /// Конструктор формы редактирования.
        /// </summary>
        /// <param name="house">DTO редактируемого дома.</param>
        /// <param name="controller">Контроллер для обновления данных.</param>
        public EditForm(HouseDTO house, HouseController controller)
        {
            InitializeComponent();
            _original = house;
            _controller = controller;
            LoadData();
        }

        /// <summary>
        /// Загружает данные дома в текстовые поля формы.
        /// </summary>
        private void LoadData()
        {
            txtStreet.Text = _original.Street;
            txtCity.Text = _original.City;
            txtYear.Text = _original.YearBuilt.ToString();
            txtApartments.Text = _original.ApartmentsCount.ToString();
            txtValue.Text = _original.Value.ToString();
            txtArea.Text = _original.Area.ToString();
            txtFloors.Text = _original.FloorsCount.ToString();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Сохранить". Выполняет валидацию и передаёт обновлённые данные в контроллер.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtYear.Text, out int year))
                    throw new ArgumentException("Год должен быть целым числом");
                if (!int.TryParse(txtApartments.Text, out int apartments))
                    throw new ArgumentException("Количество квартир должно быть целым числом");
                if (!decimal.TryParse(txtValue.Text, out decimal value))
                    throw new ArgumentException("Стоимость должна быть числом");
                if (!double.TryParse(txtArea.Text, out double area))
                    throw new ArgumentException("Площадь должна быть числом");
                if (!int.TryParse(txtFloors.Text, out int floors))
                    throw new ArgumentException("Количество этажей должно быть целым числом");

                _controller.UpdateHouse(
                    _original.Key,
                    txtStreet.Text.Trim(),
                    txtCity.Text.Trim(),
                    year,
                    apartments,
                    value,
                    area,
                    floors
                );
                MessageBox.Show("Данные обновлены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ExceptionHandler.MessageBox(this.Handle, ex.Message, "Ошибка ввода", 0x10);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Отмена". Закрывает форму без сохранения.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}