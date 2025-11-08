using Komp1JWT.CQRS.DTO;
using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;

namespace Komp1JWT.CQRS.CommandList
{
    public class GiveStatsCommand : IRequest<IEnumerable<AssetCategoryDTO>>
    {

        public class GiveStatsCommandHandler : IRequestHandler<GiveStatsCommand, IEnumerable<AssetCategoryDTO>>
        {
            private readonly ItCompany1135Context db;
            public GiveStatsCommandHandler(ItCompany1135Context db)
            {
                this.db = db;
            }

            public async Task<IEnumerable<AssetCategoryDTO>> HandleAsync(GiveStatsCommand request, CancellationToken ct = default)
            {

                return await db.AssetCategories
                    .Select(s => new AssetCategoryDTO
                    {
                        Name = s.Name,
                        Description = s.Description,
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
