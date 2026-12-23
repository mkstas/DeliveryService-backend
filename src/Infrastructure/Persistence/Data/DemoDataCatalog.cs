using System.Collections.Generic;

namespace Infrastructure.Persistence.Data
{
    /// <summary>
    /// Provides deterministic demo data used by database seeding.
    /// </summary>
    internal static class DemoDataCatalog
    {
        /// <summary>
        /// The email prefix for generated demo users.
        /// </summary>
        public const string UserEmailPrefix = "demo.user";

        /// <summary>
        /// The default password for generated demo users.
        /// </summary>
        public const string UserPassword = "Demo1234!";

        /// <summary>
        /// The number of ingredients assigned to each demo dish.
        /// </summary>
        public const int IngredientsPerDish = 4;

        /// <summary>
        /// The number of specifications assigned to each demo dish.
        /// </summary>
        public const int SpecificationsPerDish = 2;

        /// <summary>
        /// Gets the user names.
        /// </summary>
        public static IReadOnlyList<string> UserNames { get; } =
        [
            "Иван Иванов",
            "Мария Петрова",
            "Алексей Смирнов",
            "Елена Кузнецова",
            "Дмитрий Попов",
            "Ольга Васильева",
            "Сергей Николаев",
            "Анна Фёдорова",
            "Павел Морозов",
            "Наталья Волкова",
            "Артём Лебедев",
            "Ирина Козлова"
        ];

        /// <summary>
        /// Gets the restaurant names.
        /// </summary>
        public static IReadOnlyList<string> RestaurantNames { get; } =
        [
            "Русская кухня",
            "Пиццерия у Антонио",
            "Зелёная тарелка",
            "Морской бриз",
            "Пекарня и кофе",
            "Шашлычная",
            "Суповая лавка",
            "Сладкий угол",
            "Паста-бар",
            "Стейк-хаус",
            "Завтрак на двоих",
            "Домашняя столовая"
        ];

        /// <summary>
        /// Gets the category names.
        /// </summary>
        public static IReadOnlyList<string> CategoryNames { get; } =
        [
            "Завтраки",
            "Салаты",
            "Супы",
            "Горячие блюда",
            "Закуски",
            "Выпечка",
            "Десерты",
            "Напитки",
            "Пицца",
            "Паста",
            "Мясные блюда",
            "Рыбные блюда"
        ];

        /// <summary>
        /// Gets the specification names.
        /// </summary>
        public static IReadOnlyList<string> SpecificationNames { get; } =
        [
            "Вес",
            "Калорийность",
            "Время приготовления",
            "Острота",
            "Порция",
            "Температура подачи",
            "Объём",
            "Размер",
            "Срок годности",
            "Уровень сложности",
            "Диетические свойства",
            "Состав"
        ];

        /// <summary>
        /// Gets the ingredient names.
        /// </summary>
        public static IReadOnlyList<string> IngredientNames { get; } =
        [
            "Мука",
            "Яйца",
            "Молоко",
            "Сливочное масло",
            "Сыр",
            "Томаты",
            "Огурцы",
            "Лук",
            "Чеснок",
            "Оливковое масло",
            "Соль",
            "Перец",
            "Куриное филе",
            "Говядина",
            "Лосось",
            "Креветки",
            "Картофель",
            "Морковь",
            "Тыква",
            "Авокадо",
            "Киноа",
            "Шпинат",
            "Лимон",
            "Мята",
            "Сметана",
            "Базилик",
            "Шоколад",
            "Сахар",
            "Сливки",
            "Грибы",
            "Макароны",
            "Хлеб"
        ];

        /// <summary>
        /// Gets the dishes.
        /// </summary>
        public static IReadOnlyList<DemoDish> Dishes { get; } =
        [
            new("Сырники со сметаной", 390m, "Нежные сырники из творога со сметаной и ягодным соусом", 0),
            new("Салат с киноа и авокадо", 520m, "Сытный салат с киноа, авокадо и свежей зеленью", 1),
            new("Тыквенный крем-суп", 430m, "Бархатистый суп из тыквы со сливками и пряностями", 2),
            new("Курица в сливочном соусе", 690m, "Куриное филе в нежном сливочном соусе с грибами", 3),
            new("Брускетта с томатами", 350m, "Хрустящий хлеб с томатами, базиликом и чесноком", 4),
            new("Круассан с миндалём", 280m, "Слоёный круассан с миндальным кремом", 5),
            new("Чизкейк Нью-Йорк", 490m, "Классический чизкейк на песочной основе", 6),
            new("Лимонад с мятой", 250m, "Освежающий лимонад с лимоном и мятой", 7),
            new("Пицца Маргарита", 750m, "Пицца с томатным соусом, сыром и базиликом", 8),
            new("Паста Карбонара", 720m, "Паста с беконом, сыром и яичным соусом", 9),
            new("Стейк из говядины", 1290m, "Сочный стейк из говядины с овощами", 10),
            new("Лосось на сковороде", 1150m, "Филе лосося с хрустящей корочкой и лимоном", 11)
        ];

        /// <summary>
        /// Gets the available specification values by specification name.
        /// </summary>
        public static IReadOnlyDictionary<string, IReadOnlyList<string>> SpecificationValues { get; } =
            new Dictionary<string, IReadOnlyList<string>>
            {
                ["Вес"] = ["150 г", "200 г", "250 г", "300 г", "350 г", "400 г"],
                ["Калорийность"] = ["120 ккал", "250 ккал", "380 ккал", "520 ккал", "760 ккал"],
                ["Время приготовления"] = ["10 мин", "15 мин", "20 мин", "30 мин", "45 мин"],
                ["Острота"] = ["Не остро", "Слабо остро", "Средне", "Остро", "Очень остро"],
                ["Порция"] = ["1 порция", "2 порции", "3 порции"],
                ["Температура подачи"] = ["Холодное", "Тёплое", "Горячее"],
                ["Объём"] = ["200 мл", "300 мл", "400 мл", "500 мл"],
                ["Размер"] = ["S", "M", "L", "XL"],
                ["Срок годности"] = ["12 часов", "24 часа", "48 часов", "72 часа"],
                ["Уровень сложности"] = ["Простое", "Среднее", "Сложное"],
                ["Диетические свойства"] = ["Без глютена", "Низкокалорийное", "Без сахара", "Веганское", "Нет"],
                ["Состав"] = ["Основной ингредиент", "С соусом", "С зеленью", "С овощами"]
            };

        /// <summary>
        /// Gets user email.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <returns>The string.</returns>
        public static string GetUserEmail(int index) => $"{UserEmailPrefix}{index + 1:00}@delivery.test";
    }

    /// <summary>
    /// Represents demo dish.
    /// </summary>
    /// <param name="Name">The name.</param>
    /// <param name="Price">The price.</param>
    /// <param name="Description">The description.</param>
    /// <param name="CategoryIndex">The category index.</param>
    internal sealed record DemoDish(string Name, decimal Price, string Description, int CategoryIndex);
}
