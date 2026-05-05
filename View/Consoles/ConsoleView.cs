using OOP_Laba7.Controller;
using OOP_Laba7.Utils;
using System;

namespace OOP_Laba7.View.Consoles
{
    /// <summary>
    /// Консольное представление для управления домами.
    /// </summary>
    public class ConsoleView
    {
        private readonly HouseController _controller;

        public ConsoleView(HouseController controller)
        {
            _controller = controller;
        }

        public void Run()
        {
            ConsoleManager.Show();
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": ShowAllHouses(); break;
                    case "2": AddRandomHouse(); break;
                    case "3": DeleteHouse(); break;
                    case "4": EditHouse(); break;
                    case "0":
                        ConsoleManager.Close();
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Повторите.");
                        break;
                }
            }
        }

        private void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("Управление домами");
            Console.WriteLine("1. Показать все дома");
            Console.WriteLine("2. Добавить случайный дом (по ключу)");
            Console.WriteLine("3. Удалить дом по ключу");
            Console.WriteLine("4. Редактировать дом по ключу");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
        }

        private void ShowAllHouses()
        {
            Console.Clear();
            var houses = _controller.GetAllHouses();
            if (houses.Count == 0)
                Console.WriteLine("Коллекция пуста.");
            else
            {
                Console.WriteLine("Ключ\tУлица\t\tГород\t\tГод\tКварт.\tСтоимость\tПлощадь\tЭтажи");
                foreach (var h in houses)
                {
                    Console.WriteLine($"{h.Key}\t{h.Street}\t\t{h.City}\t\t{h.YearBuilt}\t{h.ApartmentsCount}\t{h.FormattedValue}\t{h.FormattedArea}\t{h.FloorsCount}");
                }
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void AddRandomHouse()
        {
            Console.Write("Введите ключ для нового дома: ");
            if (!int.TryParse(Console.ReadLine(), out int key))
            {
                Console.WriteLine("Ошибка: ключ должен быть целым числом.");
                Console.ReadKey();
                return;
            }
            try
            {
                if (_controller.ContainsKey(key))
                    Console.WriteLine($"Ключ {key} уже существует.");
                else
                {
                    _controller.AddRandomHouse(key);
                    Console.WriteLine($"Случайный дом добавлен с ключом {key}.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }

        private void DeleteHouse()
        {
            Console.Write("Введите ключ для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int key))
            {
                Console.WriteLine("Ошибка: ключ должен быть целым числом.");
                Console.ReadKey();
                return;
            }
            try
            {
                if (!_controller.ContainsKey(key))
                    Console.WriteLine($"Ключ {key} не найден.");
                else
                {
                    _controller.DeleteHouse(key);
                    Console.WriteLine($"Дом с ключом {key} удалён.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }

        private void EditHouse()
        {
            Console.Write("Введите ключ для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int key))
            {
                Console.WriteLine("Ошибка: ключ должен быть целым числом.");
                Console.ReadKey();
                return;
            }
            var house = _controller.GetHouseByKey(key);
            if (house == null)
            {
                Console.WriteLine($"Ключ {key} не найден.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nТекущие данные (ключ {key}):");
            Console.WriteLine($"Улица: {house.Street}");
            Console.WriteLine($"Город: {house.City}");
            Console.WriteLine($"Год постройки: {house.YearBuilt}");
            Console.WriteLine($"Квартир: {house.ApartmentsCount}");
            Console.WriteLine($"Стоимость: {house.FormattedValue}");
            Console.WriteLine($"Площадь: {house.FormattedArea}");
            Console.WriteLine($"Этажей: {house.FloorsCount}");

            Console.WriteLine("\nВведите новые значения (Enter = оставить текущее):");
            Console.Write($"Улица [{house.Street}]: ");
            string street = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(street)) street = house.Street;

            Console.Write($"Город [{house.City}]: ");
            string city = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(city)) city = house.City;

            Console.Write($"Год постройки [{house.YearBuilt}]: ");
            string yearStr = Console.ReadLine();
            int year = string.IsNullOrWhiteSpace(yearStr) ? house.YearBuilt : int.Parse(yearStr);

            Console.Write($"Количество квартир [{house.ApartmentsCount}]: ");
            string aptStr = Console.ReadLine();
            int apartments = string.IsNullOrWhiteSpace(aptStr) ? house.ApartmentsCount : int.Parse(aptStr);

            Console.Write($"Стоимость [{house.Value}]: ");
            string valStr = Console.ReadLine();
            decimal value = string.IsNullOrWhiteSpace(valStr) ? house.Value : decimal.Parse(valStr);

            Console.Write($"Площадь [{house.Area}]: ");
            string areaStr = Console.ReadLine();
            double area = string.IsNullOrWhiteSpace(areaStr) ? house.Area : double.Parse(areaStr);

            Console.Write($"Этажей [{house.FloorsCount}]: ");
            string floorsStr = Console.ReadLine();
            int floors = string.IsNullOrWhiteSpace(floorsStr) ? house.FloorsCount : int.Parse(floorsStr);

            try
            {
                _controller.UpdateHouse(key, street, city, year, apartments, value, area, floors);
                Console.WriteLine("Данные успешно обновлены.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }
    }
}