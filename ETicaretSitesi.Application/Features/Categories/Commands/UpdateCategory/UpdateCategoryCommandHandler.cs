using MediatR;

namespace ETicaretSitesi.Application.Features.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Unit>
    {
        // Repository enjekte edilecek
        // private readonly ICategoryRepository _repository;

        public async Task<Unit> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            // 1. Database'den mevcut kategori bulunur
            // var category = await _repository.GetByIdAsync(request.Id);
            // if (category == null)
            //     throw new Exception("Kategori bulunamadı.");

            // 2. Kategori Domain Entity üzerinde güncellenir
            // category.Update(request.Name, request.Description, request.ParentCategoryId);

            // 3. Güncellenmiş kategori kaydedilir
            // await _repository.UpdateAsync(category);

            return Unit.Value;
        }
    }
}
