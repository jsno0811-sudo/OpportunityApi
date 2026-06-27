using OpportunityApi.DTOs;
using OpportunityApi.Models;
using OpportunityApi.Repositories;

namespace OpportunityApi.Services;

public class OpportunityService : IOpportunityService
{
    private readonly IOpportunityRepository _repository;

    public OpportunityService(IOpportunityRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResultDto<OpportunityDto>> GetAllAsync(string? keyword, string? type, string? country, bool? isFullyFunded, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        pageNumber = pageNumber <= 0 ? 1 : pageNumber;
        pageSize = pageSize <= 0 ? 10 : pageSize;

        var items = await _repository.GetAllAsync(keyword, type, country, isFullyFunded, pageNumber, pageSize, cancellationToken);
        var totalCount = await _repository.CountAsync(keyword, type, country, isFullyFunded, cancellationToken);

        return new PagedResultDto<OpportunityDto>
        {
            Items = items.Select(MapToDto),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<OpportunityDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var opportunity = await _repository.GetByIdAsync(id, cancellationToken);
        return opportunity is null ? null : MapToDto(opportunity);
    }

    public async Task<OpportunityDto> CreateAsync(CreateOpportunityDto dto, CancellationToken cancellationToken)
    {
        if (dto.Deadline <= DateTime.UtcNow)
        {
            throw new ArgumentException("Deadline must be in the future.");
        }

        var entity = new Opportunity
        {
            Title = dto.Title,
            Description = dto.Description,
            Type = dto.Type,
            Country = dto.Country,
            Deadline = dto.Deadline,
            IsFullyFunded = dto.IsFullyFunded
        };

        var created = await _repository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    public async Task<OpportunityDto?> UpdateAsync(Guid id, UpdateOpportunityDto dto, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return null;
        }

        if (dto.Deadline <= DateTime.UtcNow)
        {
            throw new ArgumentException("Deadline must be in the future.");
        }

        existing.Title = dto.Title;
        existing.Description = dto.Description;
        existing.Type = dto.Type;
        existing.Country = dto.Country;
        existing.Deadline = dto.Deadline;
        existing.IsFullyFunded = dto.IsFullyFunded;

        await _repository.UpdateAsync(existing, cancellationToken);
        return MapToDto(existing);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var exists = await _repository.ExistsAsync(id, cancellationToken);
        if (!exists)
        {
            return false;
        }

        await _repository.DeleteAsync(id, cancellationToken);
        return true;
    }

    private static OpportunityDto MapToDto(Opportunity opportunity) => new()
    {
        Id = opportunity.Id,
        Title = opportunity.Title,
        Description = opportunity.Description,
        Type = opportunity.Type,
        Country = opportunity.Country,
        Deadline = opportunity.Deadline,
        IsFullyFunded = opportunity.IsFullyFunded,
        CreatedAt = opportunity.CreatedAt
    };
}
