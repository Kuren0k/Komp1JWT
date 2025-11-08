using Komp1JWT.CQRS.DTO;
using Komp1JWT.DB;
using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using MyMediator.Types;
using System.Threading;

namespace Komp1JWT.CQRS.CommandList
{
    public class CategoryRestoreCommand : IRequest
    {
        public required AssetCategoryIdDTO AssetCategoryIdDto { get; set; }
        public class CategoryRestoreCommandHandler : IRequestHandler<CategoryRestoreCommand, Unit>
        {
            private readonly ItCompany1135Context db;

            public CategoryRestoreCommandHandler(ItCompany1135Context db)
            {
                this.db = db;
            }
            public async Task<Unit> HandleAsync(CategoryRestoreCommand request, CancellationToken ct = default)
            {
                var category = await db.AssetCategories.FirstOrDefaultAsync(c => c.Id == request.AssetCategoryIdDto.Id && c.IsDeleted, ct);

                if (category == null)
                    throw new InvalidOperationException("Category not found or not deleted");

                category.IsDeleted = false;
                category.DeletedAt = null;
                category.DeletedBy = null;

                await db.SaveChangesAsync(ct);
                return Unit.Value;
            }
        }
    }
}
