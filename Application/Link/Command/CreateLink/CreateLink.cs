using Application.Common.Dtos;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Link.Command.CreateLink;

public class CreateLinkCommand : IRequest<ApiResponseDto<LinkTable>>
{
    public string LinkUrl { get; set; }
    public string UserId { get; set; }
}

public class CreateLinkCommandHandler (
    ILinkRepo linkRepo
    ): IRequestHandler<CreateLinkCommand , ApiResponseDto<LinkTable>>
{
    private readonly ILinkRepo _linkRepo = linkRepo;
    public async Task<ApiResponseDto<LinkTable>> Handle(CreateLinkCommand request, CancellationToken cancellationToken)
    {
        
        var link = new LinkTable
        {
            CreatedAt = DateTime.UtcNow,
            Url = request.LinkUrl,
            UserId = request.UserId,
            ShortUrl = GenerateShortCode(8)
        };
        await _linkRepo.CreateLinkAsync(link);
        await _linkRepo.SaveChangesAsync();
        
        return ApiResponseDto<LinkTable>.SuccessResponse(message:"Link created successfully", data: link);
    }
    
    private string GenerateShortCode(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}