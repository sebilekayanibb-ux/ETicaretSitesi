using MediatR;

namespace ETicaretSitesi.Application.Features.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Unit>
    {
        // Repository enjekte edilecek
        // private readonly ICategoryRepository _repository;

        public async Task<Unit> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            // 1. Database'den kategori bulunur
            // var category = await _repository.GetByIdAsync(request.Id);
            // if (category == null)
            //     throw new Exception("Kategori bulunamadı.");

            // 2. Kategori silinir
            // await _repository.DeleteAsync(category);

            return Unit.Value;
        }
    }
}
