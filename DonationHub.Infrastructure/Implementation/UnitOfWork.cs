using System;
using DonationHub.Application.Interfaces;

namespace DonationHub.Infrastructure.Implementation;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public ICampaignRepository CampaignRepository { get; private set; }

    public IDonationRepository DonationRepository { get; private set; }

    public ICategoryRepository CategoryRepository { get; private set; }
    public IUserRepository UserRepository { get; private set; }

    public IRefreshTokenRepository RefreshTokenRepository { get; private set; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        CampaignRepository = new CampaignRepository(_context);
        CategoryRepository = new CategoryRepository(_context);
        DonationRepository = new DonationRepository(_context);
        UserRepository = new UserRepository(_context);
        RefreshTokenRepository = new RefreshTokenRepository(_context);
    }

    public Task<int> CompleteAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public void SetOriginalRowVersion<TEntity>(TEntity entity, byte[] rowVersion) where TEntity : class
    {
        //! What is the different between `.OriginalValue` & `.CurrentValue` ?
        _context.Entry(entity).Property("RowVersion").OriginalValue = rowVersion;
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
