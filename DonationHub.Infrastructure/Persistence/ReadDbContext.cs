using DonationHub.Application.Interfaces;
using DonationHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Persistence;

public class ReadDbContext(AppDbContext context) : IReadDbContext
{
    public IQueryable<Category> Categories => context.Categories.AsNoTracking();

    public IQueryable<Campaign> Campaigns => context.Campaigns.AsNoTracking();

}
