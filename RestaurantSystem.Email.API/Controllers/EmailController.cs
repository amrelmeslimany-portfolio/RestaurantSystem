using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Email.API.Classes;
using RestaurantSystem.Email.API.DTO;
using RestaurantSystem.Email.API.Models;
using RestaurantSystem.Email.API.Repository;

namespace RestaurantSystem.Email.API.Controllers
{
    [Route("api/v1/emails")]
    [ApiController]
    public class EmailController(IWrapperRepository repositorys) : ControllerBase
    {
        [HttpPost("create")]
        public async Task<ActionResult<CustomResponse<int>>> Create([FromBody] CreateEmailDTO DTO)
        {
            try
            {
                var res = await repositorys.Emails.Create(DTO);

                if (res != 1) throw new Exception("Not Created");

                return Accepted(CustomResponse<int>.Success(res));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<int>.Fail(ex.Message));
            }
        }

        [HttpPost("create-multiple")]
        public async Task<ActionResult<CustomResponse<int>>> CreateMultiple([FromBody] List<CreateEmailDTO> DTO)
        {
            try
            {
                await repositorys.Emails.CreateMultiple(DTO);

                return Accepted(CustomResponse<int>.Success(1));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<int>.Fail(ex.Message));
            }
        }

        [HttpGet("get-unsent")]
        public async Task<ActionResult<CustomResponse<List<GetEmailModel>>>> GetUnSentList()
        {
            try
            {
                var res = await repositorys.Emails.GetUnSentList();

                return Accepted(CustomResponse<List<GetEmailModel>>.Success(res));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<List<GetEmailModel>>.Fail(ex.Message));
            }
        }
    }
}