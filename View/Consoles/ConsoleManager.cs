using System.Runtime.InteropServices;

namespace OOP_Laba7.Utils
{
    /// <summary>
    /// Управление отдельным консольным окном.
    /// </summary>
    public static class ConsoleManager
    {
        private static bool _isConsoleAllocated = false;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FreeConsole();

        /// <summary>
        /// Открывает новое консольное окно, если оно ещё не открыто.
        /// </summary>
        public static void Show()
        {
            if (!_isConsoleAllocated)
            {
                AllocConsole();
                _isConsoleAllocated = true;
            }
        }

        /// <summary>
        /// Закрывает консольное окно, если оно было открыто через Show().
        /// </summary>
        public static void Close()
        {
            if (_isConsoleAllocated)
            {
                FreeConsole();
                _isConsoleAllocated = false;
            }
        }
    }
}