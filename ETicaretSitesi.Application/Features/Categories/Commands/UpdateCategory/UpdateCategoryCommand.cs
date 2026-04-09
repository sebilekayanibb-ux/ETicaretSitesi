using MediatR;

namespace ETicaretSitesi.Application.Features.Categories.Commands.UpdateCategory
{
    public record UpdateCategoryCommand(
        Guid Id,
        string Name,
        string? Description = null,
        Guid? ParentCategoryId = null) : IRequest<Unit>;
}
