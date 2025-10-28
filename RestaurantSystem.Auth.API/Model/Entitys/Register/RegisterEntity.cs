namespace RestaurantSystem.Auth.API.Model
{
    public class RegisterEntity(string firstname, string lastname, string username, byte userTypeID, byte countryID, byte genderID, string password, string? picture)
    {
        public string FullName { get; set; } = $"{firstname} {lastname}";
        public string Username { get; set; } = username;
        public byte UserTypeID { get; set; } = userTypeID;
        public short CountryID { get; set; } = countryID;
        public byte GenderID { get; set; } = genderID;
        public string Password { get; set; } = password;
        public string? Picture { get; set; } = picture;
    }
}