using ETicaretSitesi.Domain.Entities.Category;
using MediatR;

namespace ETicaretSitesi.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Guid>
    {
        // Repository enjekte edilecek
        // private readonly ICategoryRepository _repository;

        public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            // 1. Command'den gelen verilerle temiz bir Domain Entity oluşturulur
            var category = new Category(request.Name, request.Description, request.ParentCategoryId);

            // 2. Repository üzerinden veritabanına eklenir
            // await _repository.AddAsync(category);

            return category.Id;
        }
    }
}
