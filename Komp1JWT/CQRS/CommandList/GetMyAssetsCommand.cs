using Komp1JWT.CQRS.DTO;
using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;

namespace Komp1JWT.CQRS.CommandList
{
    public class GetMyAssetsCommand : IRequest<IEnumerable<AssetDTO>>
    {
        public required string userSid { get; set; }

        public class GetMyAssetsCommandHandler : IRequestHandler<GetMyAssetsCommand, IEnumerable<AssetDTO>>
        {
            private readonly ItCompany1135Context db;
            public GetMyAssetsCommandHandler(ItCompany1135Context db)
            {
                this.db = db;
            }

            public async Task<IEnumerable<AssetDTO>> HandleAsync(GetMyAssetsCommand request, CancellationToken ct = default)
            {

                return await db.Assets
                    .Where(s => s.AssignedToSid == request.userSid)
                    .Select(s => new AssetDTO
                    {
                        Id = s.Id,
                        Name = s.Name,
                        InventoryNumber = s.InventoryNumber,
                        CategoryId = s.CategoryId,
                        Location = s.Location,
                        Notes = s.Notes,
                        IsAssigned = s.IsAssigned,
                        AssignedToSid = s.AssignedToSid,
                        IsDeleted = s.IsDeleted,
                        DeletedAt = s.DeletedAt,
                        DeletedBy = s.DeletedBy,
                        CreatedAt = s.CreatedAt,
                        CreatedBy = s.CreatedBy,
                        ModifiedAt = s.ModifiedAt,
                        ModifiedBy = s.ModifiedBy
                    }).ToArrayAsync();
            }
        }


    }
}
