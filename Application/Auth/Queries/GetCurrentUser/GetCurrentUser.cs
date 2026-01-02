using Application.Common.Dtos;
using Application.Common.Dtos.UserResponseDto;
using Application.Common.Interfaces;
using Domain.Dtos;
using MediatR;

namespace Application.Auth.Queries.GetCurrentUser;

public class GetCurrentUserQuery : IRequest<ApiResponseDto<GetMeResponseDto>>
{
    
}

public class GetCurrentUserQueryHandler(IIdentityService identityService) : IRequestHandler<GetCurrentUserQuery,ApiResponseDto<GetMeResponseDto>>
{
    private readonly IIdentityService _identityService = identityService;
    public async Task<ApiResponseDto<GetMeResponseDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _identityService.GetLoggedInUser();
        return ApiResponseDto<GetMeResponseDto>.SuccessResponse(data: new GetMeResponseDto
        {
            Email = user.Email,
        }, message: "Success");
    }
}