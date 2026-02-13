using Cofoundry.Domain.Data;
using Microsoft.EntityFrameworkCore;

namespace Cofoundry.Domain.Tests.ImageAssets.Commands;

[Collection(nameof(IntegrationTestFixtureCollection))]
public class DeleteImageAssetCommandHandlerTests
{
    const string UNIQUE_PREFIX = "DelIA ";

    private readonly IntegrationTestApplicationFactory _appFactory;

    public DeleteImageAssetCommandHandlerTests(
        IntegrationTestApplicationFactory appFactory
        )
    {
        _appFactory = appFactory;
    }

    [Fact]
    public async Task CanDelete()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(CanDelete);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        await contentRepository
            .ImageAssets()
            .DeleteAsync(imageAssetId);

        var dbContext = app.Services.GetRequiredService<CofoundryDbContext>();
        var imageAsset = await dbContext
            .ImageAssets
            .AsNoTracking()
            .FilterById(imageAssetId)
            .SingleOrDefaultAsync();

        imageAsset.Should().BeNull();
    }

    [Fact]
    public async Task WhenNotExists_NoOp()
    {
        using var app = _appFactory.Create();
        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();

        await contentRepository
            .Awaiting(r => r.ImageAssets().DeleteAsync(-1))
            .Should()
            .NotThrowAsync();
    }

    [Fact]
    public async Task WhenDeleted_SendsMessage()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenDeleted_SendsMessage);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        await contentRepository
            .ImageAssets()
            .DeleteAsync(imageAssetId);

        app.Mocks
            .CountMessagesPublished<ImageAssetDeletedMessage>(m => m.ImageAssetId == imageAssetId)
            .Should().Be(1);
    }
}
