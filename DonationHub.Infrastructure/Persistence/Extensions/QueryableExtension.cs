using DonationHub.Application.Common.Models;

namespace DonationHub.Infrastructure.Persistence.Extensions;

public static class QueryableExtension
{
    public static PagedList<T> ToPagedList<T>(
        this IQueryable<T> query,
        int? page,
        int? pageSize
    )
    {
        var (normalizedPage, normalizedSize) = PagedList<T>.Normalize(page, pageSize);
        
    }
}
