using OOP_Laba7.Model;

namespace OOP_Laba7.Utils
{
    /// <summary>
    /// Вспомогательный статический класс для генерации случайных домов.
    /// </summary>
    public static class HouseRandomGenerator
    {
        private static readonly Random _rnd = new();
        private static readonly string[] Streets = { "Ленина", "Пушкина", "Гагарина", "Советская", "Мира", "Цветочная", "Лесная", "Строителей" };
        private static readonly string[] Cities = { "Москва", "Санкт-Петербург", "Екатеринбург", "Казань", "Новосибирск", "Нижний Новгород", "Красноярск", "Владивосток" };

        /// <summary>
        /// Создаёт один случайный дом со случайными характеристиками.
        /// </summary>
        public static House CreateRandomHouse()
        {
            return new House(
                street: Streets[_rnd.Next(Streets.Length)],
                city: Cities[_rnd.Next(Cities.Length)],
                yearBuilt: _rnd.Next(1900, 2025),
                apartmentsCount: _rnd.Next(1, 500),
                value: (decimal)(_rnd.NextDouble() * 50_000_000),
                area: Math.Round(_rnd.NextDouble() * 5000 + 50, 2),
                floorsCount: _rnd.Next(1, 30)
            );
        }

        /// <summary>
        /// Генерирует словарь случайных домов с уникальными случайными ключами.
        /// </summary>
        /// <param name="count">Количество домов.</param>
        /// <returns>Словарь (ключ → дом).</returns>
        public static Dictionary<int, House> GetRandomHouses(int count)
        {
            var dict = new Dictionary<int, House>();
            for (int i = 0; i < count; i++)
            {
                int key = _rnd.Next(1, 1000);
                while (dict.ContainsKey(key))
                    key = _rnd.Next(1, 1000);
                var house = CreateRandomHouse();
                house.Key = key;
                dict.Add(key, house);
            }
            return dict;
        }
    }
}