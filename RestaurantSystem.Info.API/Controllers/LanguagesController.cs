using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Info.API.Classes;
using RestaurantSystem.Info.API.DTO;
using RestaurantSystem.Info.API.Model;
using RestaurantSystem.Info.API.Repository;

namespace RestaurantSystem.Info.API.Controllers
{
    [Route("api/v1/languages")]
    [ApiController]
    public class LanguagesController(IWrapperRepository repositorys) : ControllerBase
    {
        [HttpGet("get-all")]
        public async Task<ActionResult<CustomResponse<List<LanguageModel>>>> GetAll(short TranslateID = 1)
        {
            try
            {
                var res = await repositorys.Languages.GetAll(TranslateID);
                return Ok(CustomResponse<List<LanguageModel>>.Success(res));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<List<LanguageModel>>.Fail(ex.Message));
            }
        }

        [HttpPost("add-multiple")]
        public async Task<ActionResult<CustomResponse<int>>> AddMultiple([FromBody] List<CreateLanguageDTO> languages)
        {
            try
            {
                await repositorys.Languages.AddMany(languages);
                return Ok(CustomResponse<int>.Success(1));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<int>.Fail(ex.Message));
            }
        }

        [HttpPut("update-multiple")]
        public async Task<ActionResult<CustomResponse<object>>> GetGenders([FromBody] List<UpdateLanguageDTO> languages)
        {
            try
            {
                var effectedRows = await repositorys.Languages.UpdateMany(languages);
                return Ok(CustomResponse<object>.Success(new { EffectedRows = effectedRows }));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<object>.Fail(ex.Message));
            }
        }

        [HttpPut("update-by-excel")]
        public async Task<ActionResult<CustomResponse<object>>> UpdateByExcel(IFormFile formFile)
        {
            try
            {
                if (formFile == null || formFile.Length < 0) throw new Exception("Not valid file");

                List<UpdateLanguageDTO> DataList = [];
                using var stream = new MemoryStream();
                await formFile.CopyToAsync(stream);

                using var workbook = new XLWorkbook(stream);

                var worksheet = workbook.Worksheet(1); // Read first sheet
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Skip header row

                foreach (var row in rows)
                {
                    var data = new UpdateLanguageDTO
                    {
                        LanguageId = row.Cell(1).GetValue<short>(),
                        Title = row.Cell(2).GetValue<string>(),
                        Brief = row.Cell(3).GetValue<string>()
                    };
                    DataList.Add(data);
                }

                var effectedRows = await repositorys.Languages.UpdateMany(DataList);

                return Ok(CustomResponse<object>.Success(new { EffectedRows = effectedRows }));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<object>.Fail(ex.Message));
            }
        }

        [HttpDelete("clear-all")]
        public async Task<ActionResult<CustomResponse<int>>> ClearAll()
        {
            try
            {
                await repositorys.Languages.ClearAll();

                return Ok(CustomResponse<int>.Success(1));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<int>.Fail(ex.Message));
            }
        }
    }
}