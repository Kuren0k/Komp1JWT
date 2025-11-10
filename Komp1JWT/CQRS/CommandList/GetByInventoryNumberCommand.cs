using Komp1JWT.CQRS.DTO;
using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using MyMediator.Types;
using System.Threading;

namespace Komp1JWT.CQRS.CommandList
{
    public class GetByInventoryNumberCommand : IRequest
    {
        public required AssetDTO AssetDTO { get; set; }
        public class GetByInventoryNumberCommandHandler : IRequestHandler<GetByInventoryNumberCommand, Unit>
        {
            private readonly ItCompany1135Context db;

            public GetByInventoryNumberCommandHandler(ItCompany1135Context db)
            {
                this.db = db;
            }
            public async Task<Unit> HandleAsync(GetByInventoryNumberCommand request, CancellationToken ct = default)
            {
                var asset = await db.Assets
            .Where(a => a.InventoryNumber == request.AssetDTO.InventoryNumber && !a.IsDeleted)
            .Select(a => new AssetDTO
            {
                Id = a.Id,
                Name = a.Name,
                InventoryNumber = a.InventoryNumber,
                CategoryId = a.CategoryId,
                Location = a.Location,
                Notes = a.Notes,
                IsAssigned = a.IsAssigned,
                AssignedToSid = a.AssignedToSid,
                IsDeleted = a.IsDeleted,
                DeletedAt = a.DeletedAt,
                DeletedBy = a.DeletedBy,
                CreatedAt = a.CreatedAt,
                CreatedBy = a.CreatedBy,
                ModifiedAt = a.ModifiedAt,
                ModifiedBy = a.ModifiedBy
            })
            .FirstOrDefaultAsync();

                return Unit.Value;
            }
        }
    }
}
