using OOP_Laba7.Model;

namespace OOP_Laba7.Repository
{
    /// <summary>
    /// Интерфейс репозитория для хранения домов (ключ – целое число).
    /// </summary>
    public interface IHouseRepository
    {
        /// <summary>Возвращает все дома в виде словаря (ключ → дом).</summary>
        Dictionary<int, House> GetAll();

        /// <summary>Возвращает дом по ключу или null, если не найден.</summary>
        House? GetByKey(int key);

        /// <summary>Добавляет дом с указанным ключом.</summary>
        void Add(int key, House house);

        /// <summary>Обновляет дом по ключу.</summary>
        void Update(int key, House house);

        /// <summary>Удаляет дом по ключу.</summary>
        void Delete(int key);

        /// <summary>Проверяет, существует ли дом с данным ключом.</summary>
        bool ContainsKey(int key);
    }
}