using OpportunityApi.Models;

namespace OpportunityApi.Repositories;

public interface IOpportunityRepository
{
    Task<IEnumerable<Opportunity>> GetAllAsync(string? keyword, string? type, string? country, bool? isFullyFunded, int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<int> CountAsync(string? keyword, string? type, string? country, bool? isFullyFunded, CancellationToken cancellationToken);
    Task<Opportunity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Opportunity> AddAsync(Opportunity opportunity, CancellationToken cancellationToken);
    Task UpdateAsync(Opportunity opportunity, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
}
