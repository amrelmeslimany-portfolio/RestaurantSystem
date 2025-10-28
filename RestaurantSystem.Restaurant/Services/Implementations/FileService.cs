namespace RestaurantSystem.Restaurant.API.Services
{
    public class FileService : IFileService
    {
        public async Task Upload(string FileBase64, string dirPath, string fileName)
        {
            try
            {
                var toImage = Convert.FromBase64String(FileBase64);
                var memStream = new MemoryStream(toImage);

                if (!Directory.Exists(dirPath)) Directory.CreateDirectory(dirPath);

                var filePath = Path.Combine(dirPath, fileName);

                try
                {
                    if (!File.Exists(filePath))
                    {
                        using var filestream = File.Create(filePath);
                        await memStream.CopyToAsync(filestream);
                    }
                }
                catch
                {
                    throw;
                }
            }
            catch
            {
                throw;
            }
        }
    }
}