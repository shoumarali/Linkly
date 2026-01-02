using System.Security;
using Application.Common.Dtos;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Auth.Commands.DeleteAccount;

public class DeleteAccountCommand : IRequest<ApiResponseDto<object>>
{
    public string Password { get; set; } = null!;
}

public class DeleteAccountCommandHandler(
    IIdentityService identityService 
    ) : IRequestHandler<DeleteAccountCommand, ApiResponseDto<object>>
{
    private readonly IIdentityService _identityService = identityService;
    public async Task<ApiResponseDto<object>> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        
        await _identityService.DeleteUser(request.Password); 
        return ApiResponseDto<object>.SuccessResponse(message: "User deleted successfully", statusCode: 200);
    }
}