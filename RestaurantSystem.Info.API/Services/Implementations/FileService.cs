namespace RestaurantSystem.Info.API.Services
{
    public class FileService(IWebHostEnvironment webHost) : IFileService
    {
        public async Task<string?> Upload(string FileBase64, string dirName)
        {
            try
            {
                var toImage = Convert.FromBase64String(FileBase64);
                var memStream = new MemoryStream(toImage);
                var fileName = $"{Guid.NewGuid()}.webp";
                var storingDir = Path.Combine(webHost.WebRootPath, dirName);
                if (!Directory.Exists(storingDir)) Directory.CreateDirectory(storingDir);

                try
                {
                    if (!File.Exists(storingDir))
                    {
                        using var filestream = File.Create(storingDir);
                        await memStream.CopyToAsync(filestream);
                    }
                }
                catch { }

                return fileName;
            }
            catch { }
            return null;
        }
    }
}