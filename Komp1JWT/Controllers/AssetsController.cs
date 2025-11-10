using Komp1JWT.CQRS.CommandList;
using Komp1JWT.CQRS.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyMediator.Types;

namespace Komp1JWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController : ControllerBase
    {
        private readonly Mediator mediator;
        public AssetsController(MyMediator.Types.Mediator mediator)
        {
            this.mediator = mediator;
        }


        [HttpPost("assign")]
        public async Task<ActionResult> AssignAsset(AssetIdDTO AssetIdDTO)
        {
            try
            {
                var command = new AssignAssetCommand { AssetIdDTO = AssetIdDTO };
                await mediator.SendAsync(command);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
            return Ok();
        }

        [HttpPost("unassign")]
        public async Task<ActionResult> UnassignAsset(AssetIdDTO AssetIdDTO)
        {
            try
            {
                var command = new AssignAssetCommand { AssetIdDTO = AssetIdDTO };
                await mediator.SendAsync(command);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
            return Ok();
        }

        [HttpGet("inventory/inventoryNumber")]
        public async Task<ActionResult<AssetDTO>> GetByInventoryNumber(AssetDTO AssetDTO)
        {
            try
            {
                var command = new GetByInventoryNumberCommand { AssetDTO = AssetDTO };
                await mediator.SendAsync(command);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
            return Ok();
        }

        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<AssetDTO>>> GetMyAssets()
        {
            try
            {
                string userSid = User.FindFirst("UserSid")?.Value;
                var command = new GetMyAssetsCommand { userSid = userSid };
                await mediator.SendAsync(command);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
            return Ok();
        }

        [HttpPut("{id}/relocate")]
        public async Task<ActionResult> RelocateAsset(RelocateAssetDTO relocateDto)
        {
            try
            {
                string userSid = User.FindFirst("UserSid").Value;

                var command = new RelocateAssetCommand { relocateAssetDTO = relocateDto };
                await mediator.SendAsync(command);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
