using RestaurantSystem.Auth.API.Model;

namespace RestaurantSystem.Auth.API.Repository
{
    public interface IRegisterRepository
    {
        public Task<List<UserTypesModel>> GetUserTypes(bool IsAdmin = false);

        public Task<List<CountriesModel>> GetCountries(short LanguageID = 473);

        public Task<List<GendersModel>> GetGenders(short LanguageID = 473);

        public Task<int> Register(RegisterEntity entity);
    }
}