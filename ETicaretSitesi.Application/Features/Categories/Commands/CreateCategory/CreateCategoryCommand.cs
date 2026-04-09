using MediatR;

namespace ETicaretSitesi.Application.Features.Categories.Commands.CreateCategory
{
    public record CreateCategoryCommand(
        string Name,
        string? Description = null,
        Guid? ParentCategoryId = null) : IRequest<Guid>; // Geriye yeni oluşan ID'yi döner
}
