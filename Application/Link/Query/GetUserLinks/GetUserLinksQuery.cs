using Application.Common.Dtos;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Link.Query.GetUserLinks;

public class GetUserLinksQuery : IRequest<ApiResponseDto<IEnumerable<LinkTable>>>
{
    public string UserId { get; set; } = null!;
}

public class GetUserLinksQueryHandler(ILinkRepo linkRepo) : IRequestHandler<GetUserLinksQuery, ApiResponseDto<IEnumerable<LinkTable>>>
{
    private readonly ILinkRepo _linkRepo = linkRepo;
    public async Task<ApiResponseDto<IEnumerable<LinkTable>>> Handle(GetUserLinksQuery request, CancellationToken cancellationToken)
    {
        var links = await _linkRepo.GetAllLinksForSpecificUser(request.UserId);
        return ApiResponseDto<IEnumerable<LinkTable>>.SuccessResponse(message:"success" , data: links);
    }
}