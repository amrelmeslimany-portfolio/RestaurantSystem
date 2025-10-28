using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Info.API.Classes;
using RestaurantSystem.Info.API.DTO;
using RestaurantSystem.Info.API.Model;
using RestaurantSystem.Info.API.Repository;

namespace RestaurantSystem.Info.API.Controllers
{
    [Route("api/v1/opening-times")]
    [ApiController]
    public class OpeningTimsController(IWrapperRepository repositorys) : ControllerBase
    {
        [HttpPost("create")]
        public async Task<ActionResult<CustomResponse<decimal>>> Create([FromBody] CreateOpeningTimeDTO dto)
        {
            try
            {
                var response = await repositorys.OpeningTimes.Create(dto);
                if (response.Count == 0 || response.FirstOrDefault() < 1) throw new Exception("Not created");
                return Ok(CustomResponse<decimal>.Success(response.FirstOrDefault()));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpGet("get/{restaurentID}")]
        public async Task<ActionResult<CustomResponse<List<OpeningTimeModel>>>> Get(long restaurentID, short LanguageID = 473)
        {
            try
            {
                var response = await repositorys.OpeningTimes.GetByRestaurent(restaurentID, LanguageID);

                return Ok(CustomResponse<List<OpeningTimeModel>>.Success(response));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }
    }
}