using Microsoft.EntityFrameworkCore;
using Zyp.Domain.Entities;
using Zyp.Infrastructure.Data;
using Zyp.Infrastructure.Repositories;

namespace Zyp.Tests.Unit;

public class UrlRepositoryTests
{
    [Test]
    public async Task IncrementClickCountAsync_DoesNotLoseUpdates_WhenCalledConcurrently()
    {
        var databaseName = Guid.NewGuid().ToString();
        var options = new DbContextOptionsBuilder<ZypDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        await using (var setupContext = new ZypDbContext(options))
        {
            var setupRepository = new UrlRepository(setupContext);
            await setupRepository.AddAsync(new Url
            {
                Id = Guid.NewGuid(),
                ShortUrl = "abc1234",
                LongUrl = "https://example.com/concurrent",
                CreatedAt = DateTime.UtcNow,
                ClickCount = 0
            });
        }

        const int concurrentIncrements = 100;
        var incrementTasks = Enumerable.Range(0, concurrentIncrements).Select(async _ =>
        {
            await using var context = new ZypDbContext(options);
            var repository = new UrlRepository(context);
            await repository.IncrementClickCountAsync("abc1234");
        });

        await Task.WhenAll(incrementTasks);

        await using var verifyContext = new ZypDbContext(options);
        var verifyRepository = new UrlRepository(verifyContext);
        var url = await verifyRepository.GetByShortCodeAsync("abc1234");

        Assert.That(url, Is.Not.Null);
        Assert.That(url!.ClickCount, Is.EqualTo(concurrentIncrements));
    }
}
