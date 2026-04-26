namespace OOP_Laba7.Model
{
    /// <summary>
    /// Модель предметной области – дом (объект недвижимости).
    /// </summary>
    public class House
    {
        /// <summary>Внешний ключ (задаётся пользователем).</summary>
        public int Key { get; set; }

        /// <summary>Улица, на которой расположен дом.</summary>
        public string Street { get; set; }

        /// <summary>Город, в котором расположен дом.</summary>
        public string City { get; set; }

        /// <summary>Год постройки дома.</summary>
        public int YearBuilt { get; set; }

        /// <summary>Количество квартир в доме.</summary>
        public int ApartmentsCount { get; set; }

        /// <summary>Стоимость дома (в рублях).</summary>
        public decimal Value { get; set; }

        /// <summary>Площадь дома (кв. м).</summary>
        public double Area { get; set; }

        /// <summary>Количество этажей.</summary>
        public int FloorsCount { get; set; }

        /// <summary>
        /// Конструктор с полным набором параметров.
        /// </summary>
        public House(string street, string city, int yearBuilt, int apartmentsCount,
                     decimal value, double area, int floorsCount)
        {
            Street = street;
            City = city;
            YearBuilt = yearBuilt;
            ApartmentsCount = apartmentsCount;
            Value = value;
            Area = area;
            FloorsCount = floorsCount;
        }
    }
}