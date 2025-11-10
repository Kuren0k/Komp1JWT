using Komp1JWT.CQRS.DTO;
using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using MyMediator.Types;
using System.Threading;

namespace Komp1JWT.CQRS.CommandList
{
    public class RelocateAssetCommand : IRequest
    {
        public RelocateAssetDTO relocateAssetDTO { get; set; }

        public class RelocateAssetCommandHandler : IRequestHandler<RelocateAssetCommand, Unit>
        {
            private readonly ItCompany1135Context db;

            public RelocateAssetCommandHandler(ItCompany1135Context db)
            {
                this.db = db;
            }
            public async Task<Unit> HandleAsync(RelocateAssetCommand request, CancellationToken ct = default)
            {
                var asset = await db.Assets.FirstOrDefaultAsync(a => a.Id == request.relocateAssetDTO.Id && !a.IsDeleted, ct);

                // Здесь можно добавить проверку роли пользователя (ответственный/админ), если есть механизм ролей

                asset.Location = request.relocateAssetDTO.Location;
                asset.ModifiedAt = DateTime.UtcNow;
                asset.ModifiedBy = request.relocateAssetDTO.AssignedToSid;

                await db.SaveChangesAsync(ct);

                return Unit.Value;
            }
        }
    }
}
