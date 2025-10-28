namespace RestaurantSystem.Auth.API.Services
{
    public interface IFileService
    {
        public Task Upload(string FileBase64, string dirName, string fileName);
    }
}