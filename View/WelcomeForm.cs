using OOP_Laba7.Controller;
using OOP_Laba7.View.Consoles;  

namespace OOP_Laba7.Forms
{
    public partial class WelcomeForm : Form
    {
        private readonly HouseController _controller;

        public WelcomeForm()
        {
            InitializeComponent();
            _controller = new HouseController(); // создаём контроллер один раз
        }

        private void btnConsole_Click(object sender, EventArgs e)
        {
            // Запуск консольного представления
            var consoleView = new ConsoleView(_controller);
            consoleView.Run();
        }

        private void btnWinForms_Click(object sender, EventArgs e)
        {
            // Запуск графического представления
            this.Hide();
            var mainForm = new MainForm(_controller);
            mainForm.ShowDialog();
            this.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}