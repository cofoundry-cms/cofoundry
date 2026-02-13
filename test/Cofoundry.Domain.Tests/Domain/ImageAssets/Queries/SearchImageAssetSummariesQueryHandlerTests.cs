using Cofoundry.Domain.Tests.Shared.Mocks;

namespace Cofoundry.Domain.Tests.ImageAssets.Queries;

[Collection(nameof(IntegrationTestFixtureCollection))]
public class SearchImageAssetSummariesQueryHandlerTests
{
    const string UNIQUE_PREFIX = "SrchIASumQHT ";

    private readonly IntegrationTestApplicationFactory _appFactory;

    public SearchImageAssetSummariesQueryHandlerTests(
        IntegrationTestApplicationFactory appFactory
        )
    {
        _appFactory = appFactory;
    }

    [Fact]
    public async Task CanSearch()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(CanSearch);

        using var app = _appFactory.Create();
        await app.TestData.ImageAssets().AddAsync(uniqueData);

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var result = await contentRepository
            .ImageAssets()
            .Search()
            .AsSummaries(new SearchImageAssetSummariesQuery())
            .ExecuteAsync();

        using (new AssertionScope())
        {
            result.Should().NotBeNull();
            result.Items.Should().NotBeEmpty();
        }
    }

    [Fact]
    public async Task DoesNotReturnDeletedImage()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(DoesNotReturnDeletedImage);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData, c =>
        {
            c.Tags = [uniqueData];
        });

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        await contentRepository
            .ImageAssets()
            .DeleteAsync(imageAssetId);

        var result = await contentRepository
            .ImageAssets()
            .Search()
            .AsSummaries(new SearchImageAssetSummariesQuery()
            {
                Tags = uniqueData
            })
            .ExecuteAsync();

        result.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task MapsBasicData()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(MapsBasicData);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData, c =>
        {
            c.Tags = [uniqueData];
            c.DefaultAnchorLocation = ImageAnchorLocation.BottomLeft;
        });

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var result = await contentRepository
            .ImageAssets()
            .Search()
            .AsSummaries(new SearchImageAssetSummariesQuery()
            {
                Tags = uniqueData
            })
            .ExecuteAsync();

        using (new AssertionScope())
        {
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(1);
            var item = result.Items.SingleOrDefault();

            if (item != null)
            {
                item.ImageAssetId.Should().Be(imageAssetId);
                item.Title.Should().Be(uniqueData);
                item.FileName.Should().NotBeNullOrEmpty();
                item.FileExtension.Should().Be(".jpg");
                item.FileSizeInBytes.Should().BePositive();
                item.Width.Should().Be(80);
                item.Height.Should().Be(80);
                item.DefaultAnchorLocation.Should().Be(ImageAnchorLocation.BottomLeft);
                item.Tags.Should().Contain(uniqueData);
                item.VerificationToken.Should().NotBeNullOrEmpty();
                item.FileNameOnDisk.Should().NotBeNullOrEmpty();
                item.Url.Should().NotBeNullOrEmpty();
                item.AuditData.Should().NotBeNull();
                item.AuditData.Creator.Should().NotBeNull();
            }
        }
    }

    [Fact]
    public async Task CanFilterByTag()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(CanFilterByTag);

        using var app = _appFactory.Create();
        await app.TestData.ImageAssets().AddAsync(uniqueData + " Tagged", c =>
        {
            c.Tags = [uniqueData];
        });
        await app.TestData.ImageAssets().AddAsync(uniqueData + " Untagged");

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var result = await contentRepository
            .ImageAssets()
            .Search()
            .AsSummaries(new SearchImageAssetSummariesQuery()
            {
                Tags = uniqueData
            })
            .ExecuteAsync();

        using (new AssertionScope())
        {
            result.Items.Should().HaveCount(1);
            result.Items.Single().Tags.Should().Contain(uniqueData);
        }
    }

    [Fact]
    public async Task CanFilterByDimensions()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(CanFilterByDimensions);

        using var app = _appFactory.Create();
        await app.TestData.ImageAssets().AddAsync(uniqueData, c =>
        {
            c.Tags = [uniqueData];
        });

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();

        // Filter by exact dimensions (80x80 from mock)
        var exactResult = await contentRepository
            .ImageAssets()
            .Search()
            .AsSummaries(new SearchImageAssetSummariesQuery()
            {
                Tags = uniqueData,
                Width = 80,
                Height = 80
            })
            .ExecuteAsync();

        // Filter by minimum dimensions
        var minResult = await contentRepository
            .ImageAssets()
            .Search()
            .AsSummaries(new SearchImageAssetSummariesQuery()
            {
                Tags = uniqueData,
                MinWidth = 50,
                MinHeight = 50
            })
            .ExecuteAsync();

        // Filter that should exclude (dimensions too large)
        var excludeResult = await contentRepository
            .ImageAssets()
            .Search()
            .AsSummaries(new SearchImageAssetSummariesQuery()
            {
                Tags = uniqueData,
                Width = 200,
                Height = 200
            })
            .ExecuteAsync();

        using (new AssertionScope())
        {
            exactResult.Items.Should().HaveCount(1);
            minResult.Items.Should().HaveCount(1);
            excludeResult.Items.Should().BeEmpty();
        }
    }
}
