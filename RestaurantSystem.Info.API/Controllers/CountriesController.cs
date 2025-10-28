using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Info.API.Classes;
using RestaurantSystem.Info.API.DTO;
using RestaurantSystem.Info.API.Repository;

namespace RestaurantSystem.Info.API.Controllers
{
    [Route("api/v1/countires")]
    [ApiController]
    public class CountriesController(IWrapperRepository repositorys) : ControllerBase
    {
        [HttpPost("add-multiple")]
        public async Task<ActionResult<CustomResponse<int>>> AddMultiple([FromBody] List<CreateCountryDTO> countries)
        {
            try
            {
                await repositorys.Countries.AddMany(countries);
                return Ok(CustomResponse<int>.Success(1));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<int>.Fail(ex.Message));
            }
        }
    }
}