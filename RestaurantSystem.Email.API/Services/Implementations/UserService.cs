using RestaurantSystem.Email.API.Classes;
using RestaurantSystem.Email.API.Models;

namespace RestaurantSystem.Email.API.Services
{
    public class UserService(IHttpClientFactory httpClient) : IUserService
    {
        public async Task<List<SubscribedUsersModel>> GetSubscribed()
        {
            var client = httpClient.CreateClient("UserClient");
            var request = await client.GetFromJsonAsync<CustomResponse<List<SubscribedUsersModel>>>("api/v1/users/get-subscribed");

            if (request != null && request.IsSuccess) return request!.Data;
            return [];
        }
    }
}