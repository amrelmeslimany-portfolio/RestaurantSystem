using RestaurantSystem.Info.API.DTO;
using RestaurantSystem.Info.API.Model;

namespace RestaurantSystem.Info.API.Repository
{
    public interface ILanguagesRepository
    {
        public Task<List<LanguageModel>> GetAll(short TranslateID = 1);

        public Task AddMany(List<CreateLanguageDTO> languages);

        public Task<int> UpdateMany(List<UpdateLanguageDTO> languages);

        public Task<int> ClearAll();
    }
}