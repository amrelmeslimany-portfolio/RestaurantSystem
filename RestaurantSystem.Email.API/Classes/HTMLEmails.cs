using RestaurantSystem.Email.API.Models;

namespace RestaurantSystem.Email.API.Classes
{
    public static class HTMLEmails
    {
        public static string NewRestaurant(string username, NewRestaurantCreatedEvent restaurant)
        {
            string template = File.ReadAllText("Templates/NewRestaurantEmailTemplate.html"); // Load the email template
            return template.Replace("{{UserName}}", username)
                           .Replace("{{RestaurantName}}", restaurant.Name)
                           .Replace("{{RestaurantAddress}}", restaurant.Address)
                           .Replace("{{CreatedAt}}", restaurant.CreatedAt.ToString());
        }
    }
}