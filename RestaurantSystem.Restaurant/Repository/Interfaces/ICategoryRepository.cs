using RestaurantSystem.Restaurant.API.DTO;
using RestaurantSystem.Restaurant.API.Model;

namespace RestaurantSystem.Restaurant.API.Repository
{
    public interface ICategoryRepository
    {
        public Task<List<decimal>> Create(string title);

        public Task<List<CategoryModel>> Get(short languageID, byte responseType);

        public Task<int> Translate(TranslateCategoryDTO dto);
    }
}