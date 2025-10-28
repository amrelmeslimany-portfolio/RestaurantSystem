using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RestaurantSystem.Auth.API.Classes;
using RestaurantSystem.Auth.API.DTO;
using RestaurantSystem.Auth.API.Model;
using RestaurantSystem.Auth.API.Repository;
using RestaurantSystem.Auth.API.Services;

namespace RestaurantSystem.Auth.API.Controllers
{
    [Route("api/v1/register")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly IWrapperRepository _repositorys;
        private readonly IFileService _fileService;
        private readonly IPasswordService _passwordService;

        private readonly string _profileImgPath;

        public RegisterController(IWrapperRepository repositorys, IFileService fileService, IConfiguration configuration, IPasswordService passwordService)
        {
            _repositorys = repositorys;
            _fileService = fileService;
            _passwordService = passwordService;

            _profileImgPath = configuration.GetValue<string>("AppSettings:Uploads:ProfileImgPath") ?? "";
        }

        [HttpGet("get-genders")]
        public async Task<ActionResult<CustomResponse<List<GendersModel>>>> GetGenders(short LanguageID = 473)
        {
            try
            {
                var res = await _repositorys.Register.GetGenders(LanguageID);
                return Ok(CustomResponse<List<GendersModel>>.Success(res));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<List<GendersModel>>.Fail(ex.Message));
            }
        }

        [HttpGet("get-countries")]
        public async Task<ActionResult<CustomResponse<List<CountriesModel>>>> GetCountries(short LanguageID = 473)
        {
            try
            {
                var res = await _repositorys.Register.GetCountries(LanguageID);
                return Ok(CustomResponse<List<CountriesModel>>.Success(res));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<List<CountriesModel>>.Fail(ex.Message));
            }
        }

        [HttpGet("get-usertypes")]
        public async Task<ActionResult<CustomResponse<List<UserTypesModel>>>> GetUserTypes(bool IsAdmin = false)
        {
            try
            {
                var res = await _repositorys.Register.GetUserTypes(IsAdmin);
                return Ok(CustomResponse<List<UserTypesModel>>.Success(res));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<List<UserTypesModel>>.Fail(ex.Message));
            }
        }

        [HttpPost("client")]
        public async Task<ActionResult<CustomResponse<int>>> ClientRegister(RegisterDTO dto)
        {
            try
            {
                var hashedPassword = _passwordService.HashPassword(dto.Password);

                RegisterEntity registerEntity = new(dto.FirstName, dto.LastName, dto.Username, dto.UserTypeID, dto.CountryID, dto.GenderID, hashedPassword, null);

                if (!dto.PictureBase64.IsNullOrEmpty())
                {
                    string filename = $"{Guid.NewGuid().ToString().Replace("-", "")}.jpg";
                    await _fileService.Upload(dto.PictureBase64!, _profileImgPath, filename);
                    registerEntity.Picture = filename;
                }

                var res = await _repositorys.Register.Register(registerEntity);

                if (res < 1) return BadRequest(CustomResponse<int>.Fail("Account not register"));

                return Ok(CustomResponse<int>.Success(1));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<int>.Fail(ex.Message));
            }
        }
    }
}