namespace OOP_Laba7.Utils
{
    /// <summary>
    /// Статический класс для валидации полей дома.
    /// </summary>
    public static class Validator
    {
        /// <summary>Проверяет корректность названия улицы.</summary>
        /// <param name="street">Название улицы.</param>
        /// <exception cref="ArgumentException">Выбрасывается при неверном значении.</exception>
        public static void ValidateStreet(string street)
        {
            if (string.IsNullOrWhiteSpace(street))
                throw new ArgumentException("Улица не может быть пустой");
            if (street.Length < 2)
                throw new ArgumentException("Название улицы должно содержать минимум 2 символа");
            if (street.Any(char.IsDigit))
                throw new ArgumentException("Улица не должна содержать цифры");
        }

        /// <summary>Проверяет корректность названия города.</summary>
        public static void ValidateCity(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("Город не может быть пустым");
            if (city.Length < 2)
                throw new ArgumentException("Название города должно содержать минимум 2 символа");
            if (city.Any(char.IsDigit))
                throw new ArgumentException("Город не должен содержать цифры");
        }

        /// <summary>Проверяет год постройки.</summary>
        public static void ValidateYearBuilt(int year)
        {
            int current = DateTime.Now.Year;
            if (year < 1800 || year > current)
                throw new ArgumentException($"Год постройки должен быть между 1800 и {current}");
        }

        /// <summary>Проверяет количество квартир.</summary>
        public static void ValidateApartmentsCount(int count)
        {
            if (count < 0)
                throw new ArgumentException("Количество квартир не может быть отрицательным");
            if (count > 10000)
                throw new ArgumentException("Количество квартир не может превышать 10 000");
        }

        /// <summary>Проверяет стоимость дома.</summary>
        public static void ValidateValue(decimal value)
        {
            if (value < 0)
                throw new ArgumentException("Стоимость не может быть отрицательной");
            if (value > 1_000_000_000)
                throw new ArgumentException("Стоимость не может превышать 1 000 000 000 ₽");
        }

        /// <summary>Проверяет площадь дома.</summary>
        public static void ValidateArea(double area)
        {
            if (area <= 0)
                throw new ArgumentException("Площадь должна быть положительной");
            if (area > 1_000_000)
                throw new ArgumentException("Площадь не может превышать 1 000 000 м²");
        }

        /// <summary>Проверяет количество этажей.</summary>
        public static void ValidateFloorsCount(int floors)
        {
            if (floors <= 0)
                throw new ArgumentException("Количество этажей должно быть больше 0");
            if (floors > 200)
                throw new ArgumentException("Количество этажей не может превышать 200");
        }
    }
}