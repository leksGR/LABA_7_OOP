using OOP_Laba7.Model;

namespace OOP_Laba7.Repository
{
    /// <summary>
    /// Реализация репозитория на основе Dictionary&lt;int, House&gt;.
    /// </summary>
    public class HouseRepository : IHouseRepository
    {
        private readonly Dictionary<int, House> _houses;

        /// <summary>
        /// Конструктор по умолчанию – создаёт пустой словарь.
        /// </summary>
        public HouseRepository()
        {
            _houses = new Dictionary<int, House>();
        }

        /// <summary>
        /// Конструктор с начальными данными.
        /// </summary>
        /// <param name="initialData">Словарь начальных домов.</param>
        public HouseRepository(Dictionary<int, House> initialData)
        {
            _houses = new Dictionary<int, House>(initialData);
        }

        /// <inheritdoc />
        public Dictionary<int, House> GetAll() => _houses;

        /// <inheritdoc />
        public House? GetByKey(int key) => _houses.TryGetValue(key, out var house) ? house : null;

        /// <inheritdoc />
        public void Add(int key, House house)
        {
            if (_houses.ContainsKey(key))
                throw new ArgumentException($"Ключ {key} уже существует");
            house.Key = key;
            _houses.Add(key, house);
        }

        /// <inheritdoc />
        public void Update(int key, House house)
        {
            if (!_houses.ContainsKey(key))
                throw new KeyNotFoundException($"Ключ {key} не найден");
            house.Key = key;
            _houses[key] = house;
        }

        /// <inheritdoc />
        public void Delete(int key)
        {
            if (!_houses.ContainsKey(key))
                throw new KeyNotFoundException($"Ключ {key} не найден");
            _houses.Remove(key);
        }

        /// <inheritdoc />
        public bool ContainsKey(int key) => _houses.ContainsKey(key);
    }
}