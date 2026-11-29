using System;
using DonationHub.Domain.Entities;

namespace DonationHub.Application.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<bool> HasCampaignsAsync(Guid categoryId, CancellationToken cancellationToken);
}
