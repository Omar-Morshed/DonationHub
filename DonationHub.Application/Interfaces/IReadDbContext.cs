using DonationHub.Domain.Entities;

namespace DonationHub.Application.Interfaces;

public interface IReadDbContext
{
    IQueryable<Category> Categories { get; }
    IQueryable<Campaign> Campaigns { get; }
}
