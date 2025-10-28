using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.User.API.Classes;
using RestaurantSystem.User.API.Model;
using RestaurantSystem.User.API.Repository;

namespace RestaurantSystem.User.API.Controllers
{
    [Route("api/v1/users")]
    [ApiController]
    public class UserController(IWrapperRepository repositorys) : ControllerBase
    {
        [HttpGet("get-subscribed")]
        public async Task<ActionResult<CustomResponse<List<SubscribedUserModel>>>> GetSubscribed()
        {
            try
            {
                var res = await repositorys.Users.GetSubscribed();

                return Ok(CustomResponse<List<SubscribedUserModel>>.Success(res));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }
    }
}