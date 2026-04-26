using OOP_Laba7.Controller;

namespace OOP_Laba7.Forms
{
    /// <summary>
    /// Приветственная форма, отображаемая при запуске приложения.
    /// </summary>
    public partial class WelcomeForm : Form
    {
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public WelcomeForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Продолжить".
        /// Скрывает приветственную форму, создаёт контроллер и открывает главную форму.
        /// </summary>
        /// <param name="sender">Объект-отправитель (кнопка).</param>
        /// <param name="e">Параметры события.</param>
        private void btnContinue_Click(object sender, EventArgs e)
        {
            this.Hide();
            var controller = new HouseController();
            var mainForm = new MainForm(controller);
            mainForm.ShowDialog();
            this.Close();
        }
    }
}