namespace RestaurantSystem.Restaurant.API.Services
{
    public interface IFileService
    {
        public Task Upload(string FileBase64, string dirPath, string fileName);
    }
}