using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Restaurant.API.Classes;
using RestaurantSystem.Restaurant.API.DTO;
using RestaurantSystem.Restaurant.API.Model;
using RestaurantSystem.Restaurant.API.Models;
using RestaurantSystem.Restaurant.API.Repository;
using RestaurantSystem.Restaurant.API.Services;

namespace RestaurantSystem.Restaurant.API.Controllers
{
    [Route("api/v1/restaurants")]
    [ApiController]
    public class RestaurantController(IWrapperRepository repositorys, IEmailService emailService) : ControllerBase
    {
        [HttpPost("create")]
        public async Task<ActionResult<CustomResponse<decimal>>> Create([FromBody] CreateRestaurantDTO DTO)
        {
            try
            {
                var res = await repositorys.Restaurant.Create(DTO);

                if (res == null || res.Count < 1 || res.FirstOrDefault() < 1) throw new Exception("Not Created");

                // Event all
                await emailService.Send<NewRestaurantCreatedEvent>("restaurant.create", new NewRestaurantCreatedEvent
                {
                    RestaurantID = (long)res.FirstOrDefault(),
                    Address = DTO.Address,
                    Name = DTO.Title
                });

                return Ok(CustomResponse<decimal>.Success(res.FirstOrDefault()));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<decimal>.Fail(ex.Message));
            }
        }

        [HttpGet("get/{RestaurantID}")]
        public async Task<ActionResult<CustomResponse<List<RestaurantModel>>>> Get(long RestaurantID = 0, short LanguageID = 473)
        {
            try
            {
                var res = await repositorys.Restaurant.Get(LanguageID, RestaurantID);

                return Ok(CustomResponse<List<RestaurantModel>>.Success(res));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpPut("translate")]
        public async Task<ActionResult<CustomResponse<int>>> Translate(TranslateRestaurantDTO dto)
        {
            try
            {
                var res = await repositorys.Restaurant.Translate(dto);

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