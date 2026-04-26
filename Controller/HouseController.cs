using OOP_Laba7.DTO;
using OOP_Laba7.Repository;
using OOP_Laba7.Service;
using OOP_Laba7.Utils;

namespace OOP_Laba7.Controller
{
    /// <summary>
    /// Контроллер – связывает представление (формы) с сервисом и репозиторием.
    /// </summary>
    public class HouseController
    {
        private readonly HouseService _service;

        /// <summary>
        /// Конструктор по умолчанию. Создаёт пустой репозиторий без начальных данных.
        /// </summary>
        public HouseController()
        {
            var repository = new HouseRepository(); // пустой репозиторий
            _service = new HouseService(repository);
        }

        /// <summary>Возвращает список всех домов в виде DTO для отображения.</summary>
        public List<HouseDTO> GetAllHouses()
        {
            var houses = _service.GetAll();
            return houses.Values.Select(h => new HouseDTO
            {
                Key = h.Key,
                Street = h.Street,
                City = h.City,
                YearBuilt = h.YearBuilt,
                ApartmentsCount = h.ApartmentsCount,
                Value = h.Value,
                Area = h.Area,
                FloorsCount = h.FloorsCount
            }).ToList();
        }

        /// <summary>Возвращает DTO дома по ключу или null, если не найден.</summary>
        public HouseDTO? GetHouseByKey(int key)
        {
            var house = _service.GetByKey(key);
            if (house == null) return null;
            return new HouseDTO
            {
                Key = house.Key,
                Street = house.Street,
                City = house.City,
                YearBuilt = house.YearBuilt,
                ApartmentsCount = house.ApartmentsCount,
                Value = house.Value,
                Area = house.Area,
                FloorsCount = house.FloorsCount
            };
        }

        /// <summary>Добавляет дом с полным набором параметров.</summary>
        public void AddHouse(int key, string street, string city, int yearBuilt, int apartmentsCount,
                             decimal value, double area, int floorsCount)
        {
            _service.Add(key, street, city, yearBuilt, apartmentsCount, value, area, floorsCount);
        }

        /// <summary>Добавляет случайно сгенерированный дом с указанным ключом.</summary>
        public void AddRandomHouse(int key)
        {
            var randomHouse = HouseRandomGenerator.CreateRandomHouse();
            AddHouse(key,
                randomHouse.Street,
                randomHouse.City,
                randomHouse.YearBuilt,
                randomHouse.ApartmentsCount,
                randomHouse.Value,
                randomHouse.Area,
                randomHouse.FloorsCount);
        }

        /// <summary>Обновляет данные существующего дома.</summary>
        public void UpdateHouse(int key, string street, string city, int yearBuilt, int apartmentsCount,
                                decimal value, double area, int floorsCount)
        {
            _service.Update(key, street, city, yearBuilt, apartmentsCount, value, area, floorsCount);
        }

        /// <summary>Удаляет дом по ключу.</summary>
        public void DeleteHouse(int key) => _service.Delete(key);

        /// <summary>Проверяет, существует ли дом с указанным ключом.</summary>
        public bool ContainsKey(int key) => _service.ContainsKey(key);
    }
}