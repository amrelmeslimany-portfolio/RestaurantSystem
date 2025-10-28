using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RestaurantSystem.Restaurant.API.Classes;
using RestaurantSystem.Restaurant.API.DTO;
using RestaurantSystem.Restaurant.API.Model;
using RestaurantSystem.Restaurant.API.Repository;
using RestaurantSystem.Restaurant.API.Services;

namespace RestaurantSystem.Restaurant.API.Controllers
{
    [Route("api/v1/restaurant-images")]
    [ApiController]
    public class RestaurantImagesController(IWrapperRepository repositorys, IConfiguration configuration, IFileService fileService) : ControllerBase
    {
        private readonly string _imagesPath = configuration.GetSection("AppSettings").GetValue<string>("Uploads:RestaurantImgPath") ?? "";

        [HttpPost("upload")]
        public async Task<ActionResult<CustomResponse<int>>> Create([FromBody] UploadRestaurantImageDTO DTO)
        {
            try
            {
                string imageName = Guid.NewGuid().ToString().Replace("-", "") + ".jpg";
                await fileService.Upload(DTO.ImageBase64, _imagesPath, imageName);
                var res = await repositorys.RestaurantImages.Create(new Model.RestaurantImangeEntity
                {
                    IsThumbnail = DTO.IsThumbnail,
                    RestaurantID = DTO.RestaurantID,
                    Pathname = imageName
                });

                if (res.Count < 1 && res.FirstOrDefault() < 0) throw new Exception("Not Created");

                return Ok(CustomResponse<int>.Success(1));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpGet("get-list/{resturantID}")]
        [EnableRateLimiting("IPRateLimit")]
        public async Task<ActionResult<CustomResponse<List<RestaurantImageModel>>>> GetList(long resturantID)
        {
            try
            {
                List<RestaurantImageModel> res = await repositorys.RestaurantImages.GetListByRestaurantID(resturantID);

                return Ok(CustomResponse<List<RestaurantImageModel>>.Success(res));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }
    }
}