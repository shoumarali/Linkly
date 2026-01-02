using Application.Common.Dtos;
using Application.Link.Query.GetUserLinks;
using Domain.Entities;
using Domain.Repositories;
using MediatR;
namespace Application.Link.Query.GetUserLinkById;




public class GetUserLinkById : IRequest<ApiResponseDto<LinkTable>>
{
    public string UserId { get; set; } = null!;
    public int LinkId { get; set; } 
}

public class GetUserLinkByIdHandler(ILinkRepo linkRepo) : IRequestHandler<GetUserLinkById, ApiResponseDto<LinkTable>>
{
    private readonly ILinkRepo _linkRepo = linkRepo;
 

    public async Task<ApiResponseDto<LinkTable>> Handle(GetUserLinkById request, CancellationToken cancellationToken)
    {
        var link = await _linkRepo.GetLinkByUserId(request.UserId, request.LinkId);
        return ApiResponseDto<LinkTable>.SuccessResponse(message:"Success",data: link);
    }
}