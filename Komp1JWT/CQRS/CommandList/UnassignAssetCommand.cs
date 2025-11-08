using Komp1JWT.CQRS.DTO;
using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using MyMediator.Types;
using System.Threading;

namespace Komp1JWT.CQRS.CommandList
{
    public class UnassignAssetCommand : IRequest
    {
        public required AssetIdDTO AssetIdDTO { get; set; }
        public class UnassignAssetCommandHandler : IRequestHandler<UnassignAssetCommand, Unit>
        {
            private readonly ItCompany1135Context db;

            public UnassignAssetCommandHandler(ItCompany1135Context db)
            {
                this.db = db;
            }
            public async Task<Unit> HandleAsync(UnassignAssetCommand request, CancellationToken ct = default)
            {
                var asset = await db.Assets.FirstOrDefaultAsync(a => a.Id == request.AssetIdDTO.Id && !a.IsDeleted, ct);

                if (asset == null)
                    throw new InvalidOperationException("Asset not found");

                if (!asset.IsAssigned || asset.AssignedToSid != request.AssetIdDTO.AssignedToSid)
                    throw new InvalidOperationException("Asset not assigned to the user");

                asset.IsAssigned = false;
                asset.AssignedToSid = null;

                asset.ModifiedAt = DateTime.UtcNow;
                asset.ModifiedBy = request.AssetIdDTO.AssignedToSid;

                await db.SaveChangesAsync(ct);
                return Unit.Value;
            }
        }
    }
}
