using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Restaurant.API.Classes;
using RestaurantSystem.Restaurant.API.DTO;
using RestaurantSystem.Restaurant.API.Model;
using RestaurantSystem.Restaurant.API.Repository;

namespace RestaurantSystem.Restaurant.API.Controllers
{
    [Route("api/v1/categorys")]
    [ApiController]
    public class CategoryController(IWrapperRepository repositorys) : ControllerBase
    {
        [HttpPost("create")]
        public async Task<ActionResult<CustomResponse<decimal>>> Create([FromBody] string title)
        {
            try
            {
                var res = await repositorys.Categorys.Create(title);

                if (res == null || res.Count < 1 || res.FirstOrDefault() < 1) throw new Exception("Not Created");

                return Ok(CustomResponse<decimal>.Success(res.FirstOrDefault()));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<decimal>.Fail(ex.Message));
            }
        }

        [HttpGet("get")]
        public async Task<ActionResult<CustomResponse<List<CategoryModel>>>> Get(short LanguageID = 473, byte ResponseType = 0)
        {
            try
            {
                var res = await repositorys.Categorys.Get(LanguageID, ResponseType);

                return Ok(CustomResponse<List<CategoryModel>>.Success(res));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpPut("translate")]
        public async Task<ActionResult<CustomResponse<int>>> Translate(TranslateCategoryDTO dto)
        {
            try
            {
                var res = await repositorys.Categorys.Translate(dto);

                if (res < 1) throw new Exception("Not translated");

                return Ok(CustomResponse<int>.Success(1));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }
    }
}