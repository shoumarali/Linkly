using Application.Common.Dtos;
using Domain.Repositories;
using MediatR;

namespace Application.Link.Command.DeleteLink;

public class DeleteLinkCommand : IRequest<ApiResponseDto<object>>
{
    public int LinkId { get; set; }
    public string UserId { get; set; } = null!;
}

public class DeleteLinkCommandHandler(
    ILinkRepo linkRepo
    ) : IRequestHandler<DeleteLinkCommand, ApiResponseDto<object>>
{
    private readonly ILinkRepo _linkRepo = linkRepo;
    public async Task<ApiResponseDto<object>> Handle(DeleteLinkCommand request, CancellationToken cancellationToken)
    {
        await _linkRepo.DeleteLink(request.LinkId, request.UserId);
        await _linkRepo.SaveChangesAsync();
        
        return ApiResponseDto<object>.SuccessResponse(message: "Link Deleted Successfully");
    }
}