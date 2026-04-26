using OOP_Laba7.Model;
using OOP_Laba7.Repository;
using OOP_Laba7.Utils;

namespace OOP_Laba7.Service
{
    /// <summary>
    /// Сервис бизнес-логики для работы с домами. Содержит валидацию и правила.
    /// </summary>
    public class HouseService
    {
        private readonly IHouseRepository _repository;

        /// <summary>
        /// Конструктор с внедрением репозитория.
        /// </summary>
        /// <param name="repository">Репозиторий для доступа к данным.</param>
        public HouseService(IHouseRepository repository)
        {
            _repository = repository;
        }

        /// <summary>Возвращает все дома.</summary>
        public Dictionary<int, House> GetAll() => _repository.GetAll();

        /// <summary>Возвращает дом по ключу.</summary>
        public House? GetByKey(int key) => _repository.GetByKey(key);

        /// <summary>
        /// Добавляет новый дом после валидации.
        /// </summary>
        public void Add(int key, string street, string city, int yearBuilt, int apartmentsCount,
                        decimal value, double area, int floorsCount)
        {
            Validate(street, city, yearBuilt, apartmentsCount, value, area, floorsCount);
            var house = new House(street, city, yearBuilt, apartmentsCount, value, area, floorsCount);
            _repository.Add(key, house);
        }

        /// <summary>
        /// Обновляет существующий дом после проверки его существования и валидации.
        /// </summary>
        public void Update(int key, string street, string city, int yearBuilt, int apartmentsCount,
                           decimal value, double area, int floorsCount)
        {
            if (!_repository.ContainsKey(key))
                throw new KeyNotFoundException($"Ключ {key} не найден");
            Validate(street, city, yearBuilt, apartmentsCount, value, area, floorsCount);
            var house = new House(street, city, yearBuilt, apartmentsCount, value, area, floorsCount);
            _repository.Update(key, house);
        }

        /// <summary>
        /// Удаляет дом по ключу.
        /// </summary>
        public void Delete(int key) => _repository.Delete(key);

        /// <summary>
        /// Проверяет, существует ли дом с указанным ключом.
        /// </summary>
        public bool ContainsKey(int key) => _repository.ContainsKey(key);

        /// <summary>
        /// Внутренний метод для валидации всех полей дома.
        /// </summary>
        private void Validate(string street, string city, int yearBuilt, int apartmentsCount,
                              decimal value, double area, int floorsCount)
        {
            Validator.ValidateStreet(street);
            Validator.ValidateCity(city);
            Validator.ValidateYearBuilt(yearBuilt);
            Validator.ValidateApartmentsCount(apartmentsCount);
            Validator.ValidateValue(value);
            Validator.ValidateArea(area);
            Validator.ValidateFloorsCount(floorsCount);
        }
    }
}