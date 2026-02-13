namespace Cofoundry.Domain.Tests.ImageAssets.Queries;

[Collection(nameof(IntegrationTestFixtureCollection))]
public class GetImageAssetDetailsByIdQueryHandlerTests
{
    const string UNIQUE_PREFIX = "GIADtlByIdQHT ";

    private readonly IntegrationTestApplicationFactory _appFactory;

    public GetImageAssetDetailsByIdQueryHandlerTests(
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
            .AsDetails()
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
            c.Tags = [app.SeededEntities.TestTag.TagText, uniqueData];
            c.DefaultAnchorLocation = ImageAnchorLocation.MiddleCenter;
        });

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var result = await contentRepository
            .ImageAssets()
            .GetById(imageAssetId)
            .AsDetails()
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
                result.FileSizeInBytes.Should().BePositive();
                result.Width.Should().Be(80);
                result.Height.Should().Be(80);
                result.DefaultAnchorLocation.Should().Be(ImageAnchorLocation.MiddleCenter);
                result.Tags.Should().HaveCount(2);
                result.Tags.Should().Contain(app.SeededEntities.TestTag.TagText);
                result.Tags.Should().Contain(uniqueData);
                result.FileUpdateDate.Should().NotBeDefault();
                result.VerificationToken.Should().NotBeNullOrEmpty();
                result.FileNameOnDisk.Should().NotBeNullOrEmpty();
                result.Url.Should().NotBeNullOrEmpty();
                result.AuditData.Should().NotBeNull();
                result.AuditData.Creator.Should().NotBeNull();
            }
        }
    }

    [Fact]
    public async Task DoesNotReturnDeletedImage()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(DoesNotReturnDeletedImage);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        await contentRepository
            .ImageAssets()
            .DeleteAsync(imageAssetId);

        var result = await contentRepository
            .ImageAssets()
            .GetById(imageAssetId)
            .AsDetails()
            .ExecuteAsync();

        result.Should().BeNull();
    }

    [Fact]
    public async Task WhenNotExists_ReturnsNull()
    {
        using var app = _appFactory.Create();
        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();

        var result = await contentRepository
            .ImageAssets()
            .GetById(-1)
            .AsDetails()
            .ExecuteAsync();

        result.Should().BeNull();
    }
}
