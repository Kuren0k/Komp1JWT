using Komp1JWT.CQRS.DTO;
using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using MyMediator.Types;
using System.Threading;

namespace Komp1JWT.CQRS.CommandList
{
    public class AssignAssetCommand : IRequest
    {
        public required AssetIdDTO AssetIdDTO { get; set; }
        public class AssignAssetCommandHandler : IRequestHandler<AssignAssetCommand, Unit>
        {
            private readonly ItCompany1135Context db;

            public AssignAssetCommandHandler(ItCompany1135Context db)
            {
                this.db = db;
            }
            public async Task<Unit> HandleAsync(AssignAssetCommand request, CancellationToken ct = default)
            {
                var asset = await db.Assets.FirstOrDefaultAsync(a => a.Id == request.AssetIdDTO.Id && !a.IsDeleted, ct);

                if (asset == null)
                    throw new InvalidOperationException("Asset not found");

                if (asset.IsAssigned)
                    throw new InvalidOperationException("Asset is already assigned");

                asset.IsAssigned = true;
                asset.AssignedToSid = request.AssetIdDTO.AssignedToSid;

                asset.ModifiedAt = DateTime.UtcNow;
                asset.ModifiedBy = request.AssetIdDTO.AssignedToSid;

                await db.SaveChangesAsync(ct);
                return Unit.Value;
            }
        }
    }
}
