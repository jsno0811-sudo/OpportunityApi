using Microsoft.EntityFrameworkCore;
using OpportunityApi.Data;
using OpportunityApi.Models;

namespace OpportunityApi.Repositories;

public class OpportunityRepository : IOpportunityRepository
{
    private readonly ApplicationDbContext _context;

    public OpportunityRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Opportunity>> GetAllAsync(string? keyword, string? type, string? country, bool? isFullyFunded, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var query = _context.Opportunities.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(o => o.Title.Contains(keyword) || o.Description.Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(o => o.Type == type);
        }

        if (!string.IsNullOrWhiteSpace(country))
        {
            query = query.Where(o => o.Country == country);
        }

        if (isFullyFunded.HasValue)
        {
            query = query.Where(o => o.IsFullyFunded == isFullyFunded.Value);
        }

        return await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(string? keyword, string? type, string? country, bool? isFullyFunded, CancellationToken cancellationToken)
    {
        var query = _context.Opportunities.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(o => o.Title.Contains(keyword) || o.Description.Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(o => o.Type == type);
        }

        if (!string.IsNullOrWhiteSpace(country))
        {
            query = query.Where(o => o.Country == country);
        }

        if (isFullyFunded.HasValue)
        {
            query = query.Where(o => o.IsFullyFunded == isFullyFunded.Value);
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<Opportunity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Opportunities.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<Opportunity> AddAsync(Opportunity opportunity, CancellationToken cancellationToken)
    {
        await _context.Opportunities.AddAsync(opportunity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return opportunity;
    }

    public async Task UpdateAsync(Opportunity opportunity, CancellationToken cancellationToken)
    {
        _context.Opportunities.Update(opportunity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var opportunity = await _context.Opportunities.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        if (opportunity is not null)
        {
            _context.Opportunities.Remove(opportunity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Opportunities.AnyAsync(o => o.Id == id, cancellationToken);
    }
}
