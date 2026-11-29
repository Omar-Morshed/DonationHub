using System;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Implementation;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<bool> HasCampaignsAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await _context.Campaigns
            .AnyAsync(c => c.CategoryId == categoryId, cancellationToken);
    }
}
