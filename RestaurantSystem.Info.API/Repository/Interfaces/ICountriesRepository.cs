using RestaurantSystem.Info.API.DTO;

namespace RestaurantSystem.Info.API.Repository
{
    public interface ICountriesRepository
    {
        public Task AddMany(List<CreateCountryDTO> countires);
    }
}