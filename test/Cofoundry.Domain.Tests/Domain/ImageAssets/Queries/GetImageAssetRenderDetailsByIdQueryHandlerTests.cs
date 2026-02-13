namespace Cofoundry.Domain.Tests.ImageAssets.Queries;

[Collection(nameof(IntegrationTestFixtureCollection))]
public class GetImageAssetRenderDetailsByIdQueryHandlerTests
{
    const string UNIQUE_PREFIX = "GIARndByIdQHT ";

    private readonly IntegrationTestApplicationFactory _appFactory;

    public GetImageAssetRenderDetailsByIdQueryHandlerTests(
        IntegrationTestApplicationFactory appFactory
        )
    {
        _appFactory = appFactory;
    }

    [Fact]
    public async Task ReturnsRequestedImage()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(ReturnsRequestedImage);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var result = await contentRepository
            .ImageAssets()
            .GetById(imageAssetId)
            .AsRenderDetails()
            .ExecuteAsync();

        result.Should().NotBeNull();
        result?.ImageAssetId.Should().Be(imageAssetId);
    }

    [Fact]
    public async Task MapsBasicData()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(MapsBasicData);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData, c =>
        {
            c.DefaultAnchorLocation = ImageAnchorLocation.TopCenter;
        });

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var result = await contentRepository
            .ImageAssets()
            .GetById(imageAssetId)
            .AsRenderDetails()
            .ExecuteAsync();

        using (new AssertionScope())
        {
            result.Should().NotBeNull();

            if (result != null)
            {
                result.ImageAssetId.Should().Be(imageAssetId);
                result.Title.Should().Be(uniqueData);
                result.FileName.Should().NotBeNullOrEmpty();
                result.FileExtension.Should().Be(".jpg");
                result.FileNameOnDisk.Should().NotBeNullOrEmpty();
                result.Width.Should().Be(80);
                result.Height.Should().Be(80);
                result.DefaultAnchorLocation.Should().Be(ImageAnchorLocation.TopCenter);
                result.FileUpdateDate.Should().NotBeDefault();
                result.FileStamp.Should().NotBeNullOrEmpty();
                result.VerificationToken.Should().NotBeNullOrEmpty();
                result.Url.Should().NotBeNullOrEmpty();
            }
        }
    }

    [Fact]
    public async Task WhenNotExists_ReturnsNull()
    {
        using var app = _appFactory.Create();
        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();

        var result = await contentRepository
            .ImageAssets()
            .GetById(-1)
            .AsRenderDetails()
            .ExecuteAsync();

        result.Should().BeNull();
    }
}
