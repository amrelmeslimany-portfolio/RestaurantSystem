namespace RestaurantSystem.Info.API.Services
{
    public interface IFileService
    {
        public Task<string?> Upload(string FileBase64, string dirName);
    }
}