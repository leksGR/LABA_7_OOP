namespace OOP_Laba7.DTO
{
    /// <summary>
    /// DTO (Data Transfer Object) для передачи данных о доме между контроллером и представлением.
    /// </summary>
    public class HouseDTO
    {
        /// <summary>Ключ дома.</summary>
        public int Key { get; set; }

        /// <summary>Улица.</summary>
        public string Street { get; set; }

        /// <summary>Город.</summary>
        public string City { get; set; }

        /// <summary>Год постройки.</summary>
        public int YearBuilt { get; set; }

        /// <summary>Количество квартир.</summary>
        public int ApartmentsCount { get; set; }

        /// <summary>Стоимость.</summary>
        public decimal Value { get; set; }

        /// <summary>Площадь.</summary>
        public double Area { get; set; }

        /// <summary>Количество этажей.</summary>
        public int FloorsCount { get; set; }

        /// <summary>Форматированная стоимость (с символом рубля).</summary>
        public string FormattedValue => $"{Value:N0} ₽";

        /// <summary>Форматированная площадь (с единицей измерения).</summary>
        public string FormattedArea => $"{Area:F2} м²";
    }
}