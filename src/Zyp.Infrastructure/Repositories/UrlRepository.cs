using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Zyp.Application.Interfaces;
using Zyp.Domain.Entities;
using Zyp.Infrastructure.Data;

namespace Zyp.Infrastructure.Repositories;

public class UrlRepository : IUrlRepository
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> ClickCountLocks = new();

    private readonly ZypDbContext _dbContext;

    public UrlRepository(ZypDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Url?> GetByShortCodeAsync(string shortCode, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Urls
            .AsNoTracking()
            .FirstOrDefaultAsync(url => url.ShortUrl == shortCode, cancellationToken);
    }

    public async Task<Url?> GetByLongUrlAsync(string longUrl, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Urls
            .AsNoTracking()
            .FirstOrDefaultAsync(url => url.LongUrl == longUrl, cancellationToken);
    }

    public async Task<bool> ShortCodeExistsAsync(string shortCode, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Urls
            .AnyAsync(url => url.ShortUrl == shortCode, cancellationToken);
    }

    public async Task<Url> AddAsync(Url url, CancellationToken cancellationToken = default)
    {
        _dbContext.Urls.Add(url);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return url;
    }

    public Task IncrementClickCountAsync(string shortCode, CancellationToken cancellationToken = default) =>
        IncrementClickCountsAsync(
            new Dictionary<string, int> { [shortCode] = 1 },
            cancellationToken);

    public async Task IncrementClickCountsAsync(
        IReadOnlyDictionary<string, int> clickCountsByShortCode,
        CancellationToken cancellationToken = default)
    {
        foreach (var (shortCode, incrementBy) in clickCountsByShortCode)
        {
            if (incrementBy <= 0)
            {
                continue;
            }

            if (_dbContext.Database.IsRelational())
            {
                await _dbContext.Urls
                    .Where(url => url.ShortUrl == shortCode)
                    .ExecuteUpdateAsync(
                        updates => updates.SetProperty(url => url.ClickCount, url => url.ClickCount + incrementBy),
                        cancellationToken);
                continue;
            }

            await IncrementClickCountWithSynchronizationAsync(shortCode, incrementBy, cancellationToken);
        }
    }

    private async Task IncrementClickCountWithSynchronizationAsync(
        string shortCode,
        int incrementBy,
        CancellationToken cancellationToken)
    {
        var clickLock = ClickCountLocks.GetOrAdd(shortCode, _ => new SemaphoreSlim(1, 1));
        await clickLock.WaitAsync(cancellationToken);

        try
        {
            var url = await _dbContext.Urls
                .FirstOrDefaultAsync(entity => entity.ShortUrl == shortCode, cancellationToken);

            if (url is null)
            {
                return;
            }

            url.ClickCount += incrementBy;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            clickLock.Release();
        }
    }
}
