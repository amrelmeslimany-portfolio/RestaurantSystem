using RestaurantSystem.Menu.API.DTO;
using RestaurantSystem.Menu.API.Models;

namespace RestaurantSystem.Menu.API.Repository
{
    public interface IMenuRepository
    {
        public Task<List<decimal>> CreateItemAsync(CreateItemDTO dto);

        public Task<List<decimal>> CreateSectionAsync(string sectionTitle, long? categoryId);

        public Task<List<decimal>> CreateSizeAsync(string sizeTitle, string sizeBrief);

        public Task<List<ItemModel>> GetItemsAsync(GetItemDTO dto);

        public Task<List<SectionModel>> GetSectionsAsync(GetSectionDTO dto);

        public Task<List<SectionRestaurantModel>> GetSectionsByRestaurantAsync(GetSectionsRestaurantDTO dto);

        public Task<List<SizeModel>> GetSizesAsync(short? languageId);

        public Task<List<decimal>> LinkItemSizeAsync(LinkItemSizeDTO dto);

        public Task<List<decimal>> LinkSectionRestaurantAsync(LinkSectionRestaurantDTO dto);

        public Task<int> TranslateItemAsync(TranslateItemDTO dto);

        public Task<int> TranslateSectionAsync(TranslateSectionDTO dto);

        public Task<int> TranslateSizeAsync(TranslateSizeDTO dto);
    }
}