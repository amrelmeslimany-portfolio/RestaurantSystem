using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Menu.API.Classes;
using RestaurantSystem.Menu.API.DTO;
using RestaurantSystem.Menu.API.Models;
using RestaurantSystem.Menu.API.Repository;

namespace RestaurantSystem.Menu.API.Controllers
{
    [Route("api/v1/menus")]
    [ApiController]
    public class MenuController(IWrapperRepository wrapper) : ControllerBase
    {
        [HttpPost("create-item")]
        public async Task<ActionResult<CustomResponse<decimal>>> CreateItem(CreateItemDTO dto)
        {
            try
            {
                var result = await wrapper.Menu.CreateItemAsync(dto);
                if (result.Count < 1 || result.FirstOrDefault() < 1) throw new Exception("Failed to create item");
                return Ok(CustomResponse<decimal>.Success(result.FirstOrDefault()));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpPost("create-section")]
        public async Task<ActionResult<CustomResponse<List<decimal>>>> CreateSection(string sectionTitle, long? categoryId)
        {
            try
            {
                var result = await wrapper.Menu.CreateSectionAsync(sectionTitle, categoryId);
                if (result.Count < 1 || result.FirstOrDefault() < 1) throw new Exception("Failed to create item");
                return Ok(CustomResponse<decimal>.Success(result.FirstOrDefault()));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpPost("create-size")]
        public async Task<ActionResult<CustomResponse<List<decimal>>>> CreateSize(string sizeTitle, string sizeBrief)
        {
            try
            {
                var result = await wrapper.Menu.CreateSizeAsync(sizeTitle, sizeBrief);
                if (result.Count < 1 || result.FirstOrDefault() < 1) throw new Exception("Failed to create item");
                return Ok(CustomResponse<decimal>.Success(result.FirstOrDefault()));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpGet("items")]
        public async Task<ActionResult<CustomResponse<List<ItemModel>>>> GetItems([FromQuery] GetItemDTO dto)
        {
            try
            {
                var result = await wrapper.Menu.GetItemsAsync(dto);
                return Ok(CustomResponse<List<ItemModel>>.Success(result));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpGet("sections")]
        public async Task<ActionResult<CustomResponse<List<SectionModel>>>> GetSections([FromQuery] GetSectionDTO dto)
        {
            try
            {
                var result = await wrapper.Menu.GetSectionsAsync(dto);
                return Ok(CustomResponse<List<SectionModel>>.Success(result));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpGet("sections-by-restaurant")]
        public async Task<ActionResult<CustomResponse<List<SectionRestaurantModel>>>> GetSectionsByRestaurant([FromQuery] GetSectionsRestaurantDTO dto)
        {
            try
            {
                var result = await wrapper.Menu.GetSectionsByRestaurantAsync(dto);
                return Ok(CustomResponse<List<SectionRestaurantModel>>.Success(result));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpGet("sizes")]
        public async Task<ActionResult<CustomResponse<List<SizeModel>>>> GetSizes(short languageId)
        {
            try
            {
                var result = await wrapper.Menu.GetSizesAsync(languageId);
                return Ok(CustomResponse<List<SizeModel>>.Success(result));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpPost("link-item-size")]
        public async Task<ActionResult<CustomResponse<List<decimal>>>> LinkItemSize(LinkItemSizeDTO dto)
        {
            try
            {
                var result = await wrapper.Menu.LinkItemSizeAsync(dto);
                if (result.Count < 1 || result.FirstOrDefault() < 1) throw new Exception("Failed to create item");
                return Ok(CustomResponse<decimal>.Success(result.FirstOrDefault()));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpPost("link-section-restaurant")]
        public async Task<ActionResult<CustomResponse<List<decimal>>>> LinkSectionRestaurant(LinkSectionRestaurantDTO dto)
        {
            try
            {
                var result = await wrapper.Menu.LinkSectionRestaurantAsync(dto);
                if (result.Count < 1 || result.FirstOrDefault() < 1) throw new Exception("Failed to create item");
                return Ok(CustomResponse<decimal>.Success(result.FirstOrDefault()));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpPost("translate-item")]
        public async Task<ActionResult<CustomResponse<int>>> TranslateItem(TranslateItemDTO dto)
        {
            try
            {
                var result = await wrapper.Menu.TranslateItemAsync(dto);
                if (result < 1) throw new Exception("Failed to translate item");
                return Ok(CustomResponse<int>.Success(1));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpPost("translate-section")]
        public async Task<ActionResult<CustomResponse<int>>> TranslateSection(TranslateSectionDTO dto)
        {
            try
            {
                var result = await wrapper.Menu.TranslateSectionAsync(dto);
                if (result < 1) throw new Exception("Failed to translate item");
                return Ok(CustomResponse<int>.Success(1));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }

        [HttpPost("translate-size")]
        public async Task<ActionResult<CustomResponse<int>>> TranslateSize(TranslateSizeDTO dto)
        {
            try
            {
                var result = await wrapper.Menu.TranslateSizeAsync(dto);
                if (result < 1) throw new Exception("Failed to translate item");
                return Ok(CustomResponse<int>.Success(1));
            }
            catch (Exception ex)
            {
                return BadRequest(CustomResponse<string>.Fail(ex.Message));
            }
        }
    }
}