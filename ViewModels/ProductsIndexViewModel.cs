using EСommerceASPNETCore.Models;

namespace EСommerceASPNETCore.ViewModels
{
    public class ProductsIndexViewModel
    {
        public IEnumerable<Product> Products { get; set; }

        // Повний список категорій для побудови меню фільтрації
        public IEnumerable<Category> Categories { get; set; }

        // ID поточної вибраної категорії (може бути null, якщо категорія не вибрана)
        public int? CurrentCategoryId { get; set; }

        // Назва поточної вибраної категорії для відображення заголовка
        public string? CurrentCategoryName { get; set; }
    }
}
