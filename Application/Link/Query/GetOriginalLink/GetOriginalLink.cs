using Application.Common.Dtos;
using Application.Common.Dtos.Link;
using Domain.Repositories;
using MediatR;

namespace Application.Link.Query.GetOriginalLink;

public class GetOriginalLinkQuery : IRequest<ApiResponseDto<OriginalLinkResponse>>
{
    public string ShortCode { get; set; } = null!;
}

public class GetOriginalLinkQueryHandler (
    ILinkRepo linkRepo
    ): IRequestHandler<GetOriginalLinkQuery, ApiResponseDto<OriginalLinkResponse>>
{
    private readonly ILinkRepo _linkRepo = linkRepo;
    public async Task<ApiResponseDto<OriginalLinkResponse>> Handle(GetOriginalLinkQuery request, CancellationToken cancellationToken)
    {

        var link = await _linkRepo.GetLinkByShortCode(request.ShortCode);
        return ApiResponseDto<OriginalLinkResponse>.SuccessResponse(message:"Success", data: new OriginalLinkResponse
        {
            OriginalLink = link.Url
        });
    }
}