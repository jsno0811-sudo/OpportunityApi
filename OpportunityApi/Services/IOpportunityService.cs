using OpportunityApi.DTOs;
using OpportunityApi.Models;

namespace OpportunityApi.Services;

public interface IOpportunityService
{
    Task<PagedResultDto<OpportunityDto>> GetAllAsync(string? keyword, string? type, string? country, bool? isFullyFunded, int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<OpportunityDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<OpportunityDto> CreateAsync(CreateOpportunityDto dto, CancellationToken cancellationToken);
    Task<OpportunityDto?> UpdateAsync(Guid id, UpdateOpportunityDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
