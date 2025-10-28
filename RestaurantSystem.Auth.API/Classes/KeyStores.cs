namespace RestaurantSystem.Auth.API.Classes
{
    public static class KeyStores
    {
        public static string JWT_SECRET_KEY = "316qFjleXC5oPA+AzJDzbhKEWl+USJ8Q57uFqYIOssMd9r79PCvwqfXzEe5K4oZl";
        public static int JWT_EXPAIRE_MINUTES = 60;
        public static string JWT_ISSUER = "RestaurantSystem";
        public static string JWT_AUDIUENCE = "RestaurantSystemAPI";

        public static int REFRESH_TOKEN_EXPIRYDAYS = 7;
    }
}