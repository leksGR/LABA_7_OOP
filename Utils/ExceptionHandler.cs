using System.Runtime.InteropServices;

namespace OOP_Laba7.Utils
{
    /// <summary>
    /// Класс для вывода сообщений об ошибках через нативное окно Windows (P/Invoke).
    /// </summary>
    public static class ExceptionHandler
    {
        /// <summary>
        /// Импортированная функция MessageBox из user32.dll.
        /// </summary>
        /// <param name="hWnd">Дескриптор родительского окна.</param>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="caption">Заголовок окна.</param>
        /// <param name="type">Тип кнопок и иконок.</param>
        /// <returns>Код нажатой кнопки.</returns>
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern nint MessageBox(nint hWnd, string text, string caption, uint type);
    }
}