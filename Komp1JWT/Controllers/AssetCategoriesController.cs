using Komp1JWT.CQRS.CommandList;
using Komp1JWT.CQRS.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyMediator.Types;

namespace Komp1JWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetCategoriesController : ControllerBase
    {
        private readonly Mediator mediator;
        public AssetCategoriesController(MyMediator.Types.Mediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("AddNewCategories")]
        public async Task<ActionResult> AddNewCategories(AssetCategoryDTO AssetCategoryDto)
        {
            try
            {
                var command = new AddNewCategoriesCommand { AssetCategoryDto = AssetCategoryDto };
                await mediator.SendAsync(command);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
            return Ok();
        }

        [HttpGet("GiveStats")]
        public async Task<ActionResult<IEnumerable<AssetCategoryDTO>>> GiveStats()
        {
            try
            {
                var command = new GiveStatsCommand {};
                await mediator.SendAsync(command);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
            return Ok();
        }

        [HttpPatch("CategoryRestore")]
        public async Task<ActionResult> CategoryRestore(AssetCategoryIdDTO AssetCategoryIdDto)
        {
            try
            {
                var command = new CategoryRestoreCommand { AssetCategoryIdDto = AssetCategoryIdDto };
                await mediator.SendAsync(command);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
            return Ok();
        }
    }
}
