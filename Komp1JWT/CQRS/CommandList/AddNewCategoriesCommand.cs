using Komp1JWT.CQRS.DTO;
using Komp1JWT.DB;
using MyMediator.Interfaces;
using MyMediator.Types;
using System.Text.RegularExpressions;

namespace Komp1JWT.CQRS.CommandList
{
    public class AddNewCategoriesCommand : IRequest
    {
        public required AssetCategoryDTO AssetCategoryDto { get; set; }
        public class AddNewCategoriesCommandHandler : IRequestHandler<AddNewCategoriesCommand, Unit>
        {
            private readonly ItCompany1135Context db;

            public AddNewCategoriesCommandHandler(ItCompany1135Context db)
            {
                this.db = db;
            }
            public async Task<Unit> HandleAsync(AddNewCategoriesCommand request, CancellationToken ct = default)
            {
                AssetCategory assetCategory = new AssetCategory
                {
                    Name = request.AssetCategoryDto.Name,
                    Description = request.AssetCategoryDto.Description,
                    IsDeleted = request.AssetCategoryDto.IsDeleted,
                    DeletedAt = request.AssetCategoryDto.DeletedAt,
                    DeletedBy = request.AssetCategoryDto.DeletedBy,
                    CreatedAt = request.AssetCategoryDto.CreatedAt,
                    CreatedBy = request.AssetCategoryDto.CreatedBy,
                    ModifiedAt = request.AssetCategoryDto.ModifiedAt,
                    ModifiedBy = request.AssetCategoryDto.ModifiedBy
                };
                db.AssetCategories.Add(assetCategory);
                await db.SaveChangesAsync();
                return Unit.Value;
            }
        }
    }
}
