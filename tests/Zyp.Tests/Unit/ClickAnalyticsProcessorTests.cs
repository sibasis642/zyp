using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Zyp.Application.Interfaces;
using Zyp.Application.Models;
using Zyp.Application.Services;
using Zyp.Domain.Entities;
using Zyp.Infrastructure.Data;
using Zyp.Infrastructure.Repositories;

namespace Zyp.Tests.Unit;

public class ClickAnalyticsProcessorTests
{
    [Test]
    public async Task ProcessClickEventsAsync_ConsolidatesEvents_BeforeRepositoryUpdate()
    {
        var repository = Substitute.For<IUrlRepository>();
        var processor = new ClickAnalyticsProcessor(repository);
        var clickEvents = new[]
        {
            new ClickAnalyticsEvent { ShortCode = "abc1234", ClickedAtUtc = DateTime.UtcNow },
            new ClickAnalyticsEvent { ShortCode = "abc1234", ClickedAtUtc = DateTime.UtcNow },
            new ClickAnalyticsEvent { ShortCode = "xyz9876", ClickedAtUtc = DateTime.UtcNow }
        };

        await processor.ProcessClickEventsAsync(clickEvents);

        await repository.Received(1).IncrementClickCountsAsync(
            Arg.Is<IReadOnlyDictionary<string, int>>(counts =>
                counts.Count == 2
                && counts["abc1234"] == 2
                && counts["xyz9876"] == 1),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task ProcessClickEventsAsync_DoesNothing_WhenBatchIsEmpty()
    {
        var repository = Substitute.For<IUrlRepository>();
        var processor = new ClickAnalyticsProcessor(repository);

        await processor.ProcessClickEventsAsync(Array.Empty<ClickAnalyticsEvent>());

        await repository.DidNotReceive().IncrementClickCountsAsync(
            Arg.Any<IReadOnlyDictionary<string, int>>(),
            Arg.Any<CancellationToken>());
    }
}

public class UrlRepositoryBatchIncrementTests
{
    [Test]
    public async Task IncrementClickCountsAsync_AppliesConsolidatedIncrements_PerShortCode()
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
                LongUrl = "https://example.com/one",
                CreatedAt = DateTime.UtcNow,
                ClickCount = 1
            });
            await setupRepository.AddAsync(new Url
            {
                Id = Guid.NewGuid(),
                ShortUrl = "xyz9876",
                LongUrl = "https://example.com/two",
                CreatedAt = DateTime.UtcNow,
                ClickCount = 0
            });
        }

        await using (var context = new ZypDbContext(options))
        {
            var repository = new UrlRepository(context);
            await repository.IncrementClickCountsAsync(new Dictionary<string, int>
            {
                ["abc1234"] = 4,
                ["xyz9876"] = 2
            });
        }

        await using var verifyContext = new ZypDbContext(options);
        var verifyRepository = new UrlRepository(verifyContext);
        var firstUrl = await verifyRepository.GetByShortCodeAsync("abc1234");
        var secondUrl = await verifyRepository.GetByShortCodeAsync("xyz9876");

        Assert.That(firstUrl!.ClickCount, Is.EqualTo(5));
        Assert.That(secondUrl!.ClickCount, Is.EqualTo(2));
    }
}
