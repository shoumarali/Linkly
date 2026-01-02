using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class LinkRepo (IApplicationDbContext context) : ILinkRepo
{
    private readonly IApplicationDbContext _context = context;

    public async Task<IEnumerable<LinkTable>> GetAllLinksForSpecificUser(string userId)
    {
        var links = await _context.Links
            .Where(q => q.UserId == userId)
            .ToListAsync();
        return links;
    }

    public async Task<LinkTable> CreateLinkAsync(LinkTable link)
    {
        await _context.Links.AddAsync(link);
        return link;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync(CancellationToken.None);
    }

    public async Task<LinkTable> GetLinkByShortCode(string shortUrl)
    {
        var link = await _context.Links.FirstOrDefaultAsync(q => q.ShortUrl == shortUrl);
        
        if (link == null)
            throw new NotFoundException($"Link with short code '{shortUrl}' not found");
            
        return link;
    }

    public async Task<LinkTable> GetLinkByUserId(string userId, int linkId)
    {
        var link = await _context.Links.FirstOrDefaultAsync(q => q.UserId == userId && q.Id == linkId);
        
        if (link == null)
            throw new NotFoundException($"Link for user '{userId}' not found");
            
        return link;
    }

    public void UpdateLink(LinkTable link)
    {
        _context.Links.Update(link);
    }

    public async Task DeleteLink(int linkId)
    {
        var link = await _context.Links.FindAsync(linkId);
        
        if (link == null)
            throw new NotFoundException($"Link with ID {linkId} not found");
            
        _context.Links.Remove(link);
    }

    public async Task DeleteLink(int linkId, string userId)
    {  var link = await _context.Links.FirstOrDefaultAsync(q => q.Id == linkId &&  q.UserId == userId);
        
        if (link == null)
            throw new NotFoundException($"Link with ID {linkId} not found");
            
        _context.Links.Remove(link);
    }
}