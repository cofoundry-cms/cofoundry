namespace Cofoundry.Domain.Tests.ImageAssets.Queries;

[Collection(nameof(IntegrationTestFixtureCollection))]
public class GetImageAssetRenderDetailsByIdRangeQueryHandlerTests
{
    const string UNIQUE_PREFIX = "GIARndByRngQHT ";

    private readonly IntegrationTestApplicationFactory _appFactory;

    public GetImageAssetRenderDetailsByIdRangeQueryHandlerTests(
        IntegrationTestApplicationFactory appFactory
        )
    {
        _appFactory = appFactory;
    }

    [Fact]
    public async Task ReturnsRequestedImages()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(ReturnsRequestedImages);

        using var app = _appFactory.Create();
        var imageAssetId1 = await app.TestData.ImageAssets().AddAsync(uniqueData + " 1");
        var imageAssetId2 = await app.TestData.ImageAssets().AddAsync(uniqueData + " 2");

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var result = await contentRepository
            .ImageAssets()
            .GetByIdRange([imageAssetId1, imageAssetId2])
            .AsRenderDetails()
            .ExecuteAsync();

        using (new AssertionScope())
        {
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().ContainKey(imageAssetId1);
            result.Should().ContainKey(imageAssetId2);
            result[imageAssetId1].ImageAssetId.Should().Be(imageAssetId1);
            result[imageAssetId2].ImageAssetId.Should().Be(imageAssetId2);
        }
    }

    [Fact]
    public async Task DoesNotReturnDeletedImage()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(DoesNotReturnDeletedImage);

        using var app = _appFactory.Create();
        var imageAssetId1 = await app.TestData.ImageAssets().AddAsync(uniqueData + " 1");
        var imageAssetId2 = await app.TestData.ImageAssets().AddAsync(uniqueData + " 2");

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        await contentRepository
            .ImageAssets()
            .DeleteAsync(imageAssetId1);

        var result = await contentRepository
            .ImageAssets()
            .GetByIdRange([imageAssetId1, imageAssetId2])
            .AsRenderDetails()
            .ExecuteAsync();

        using (new AssertionScope())
        {
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
            result.Should().ContainKey(imageAssetId2);
            result.Should().NotContainKey(imageAssetId1);
        }
    }

    [Fact]
    public async Task WhenNoMatchingIds_ReturnsEmptyDictionary()
    {
        using var app = _appFactory.Create();
        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();

        var result = await contentRepository
            .ImageAssets()
            .GetByIdRange([-1, -2])
            .AsRenderDetails()
            .ExecuteAsync();

        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }
}
