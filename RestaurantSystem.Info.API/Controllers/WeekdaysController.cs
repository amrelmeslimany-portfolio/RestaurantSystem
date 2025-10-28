using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Info.API.Classes;
using RestaurantSystem.Info.API.DTO;
using RestaurantSystem.Info.API.Model;
using RestaurantSystem.Info.API.Repository;

namespace RestaurantSystem.Info.API.Controllers
{
    [Route("api/v1/weekdays")]
    [ApiController]
    public class WeekdaysController(IWrapperRepository repositorys) : ControllerBase
    {
        [HttpPost("create")]
        public async Task<ActionResult<CustomResponse<decimal>>> Create([FromBody] CreateWeekdayDTO dto)
        {
            try
            {
                var response = await repositorys.Weekdays.Create(dto);
                if (response.Count == 0 || response.FirstOrDefault() < 1) throw new Exception("Not created");
                return Ok(CustomResponse<decimal>.Success(response.FirstOrDefault()));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpGet("get")]
        public async Task<ActionResult<CustomResponse<List<WeekdayModel>>>> Get(short LanguageID = 473)
        {
            try
            {
                var response = await repositorys.Weekdays.Get(LanguageID);

                return Ok(CustomResponse<List<WeekdayModel>>.Success(response));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpPut("translate")]
        public async Task<ActionResult<CustomResponse<int>>> Translate([FromBody] TranslateWeekdayDTO dto)
        {
            try
            {
                var response = await repositorys.Weekdays.Translate(dto);
                if (response < 1) throw new Exception("Not translated");
                return Ok(CustomResponse<int>.Success(1));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }
    }
}