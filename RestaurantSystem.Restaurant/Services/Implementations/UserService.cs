using RestaurantSystem.Restaurant.API.Classes;
using RestaurantSystem.Restaurant.API.Models;

namespace RestaurantSystem.Restaurant.API.Services
{
    public class UserService(IHttpClientFactory httpClient, IEmailService emailService) : IUserService
    {
        //public async Task NotifySubscribed(long ownerId, string subject, Func<SubscribedUsersModel, string> generateHtmlMessage)
        //{
        //    var subscribedUsers = await GetSubscribedUsers();
        //    if (subscribedUsers != null && subscribedUsers.Count > 0)
        //    {
        //        var emailsList = new List<SendEmailDTO>();

        //        foreach (var user in subscribedUsers)
        //        {
        //            var emailItem = new SendEmailDTO(
        //                ownerId,
        //                user.UserID,
        //                user.Username,
        //                subject,
        //                generateHtmlMessage(user)
        //            );

        //            emailsList.Add(emailItem);
        //        }

        //        await emailService.EventAll(emailsList);
        //    }
        //}

        public async Task<List<SubscribedUsersModel>> GetSubscribedUsers()
        {
            var client = httpClient.CreateClient("UserClient");
            var request = await client.GetFromJsonAsync<CustomResponse<List<SubscribedUsersModel>>>("api/v1/users/get-subscribed");

            if (request != null && request.IsSuccess) return request.Data;
            return [];
        }
    }
}