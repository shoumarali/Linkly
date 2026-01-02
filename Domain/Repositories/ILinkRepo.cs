using Domain.Entities;

namespace Domain.Repositories;

public interface ILinkRepo
{
    public Task<IEnumerable<LinkTable>> GetAllLinksForSpecificUser(string userId);
    public Task<LinkTable> CreateLinkAsync(LinkTable link);
    public Task SaveChangesAsync();
    public Task<LinkTable> GetLinkByShortCode(string shortUrl);
    public Task<LinkTable> GetLinkByUserId(string userId, int linkId);
    public void UpdateLink(LinkTable link);
    public Task DeleteLink(int linkId);
    public Task DeleteLink(int linkId, string userId);
}