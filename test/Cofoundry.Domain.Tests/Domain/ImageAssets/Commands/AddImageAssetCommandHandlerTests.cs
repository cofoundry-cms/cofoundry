using Cofoundry.Domain.Data;
using Cofoundry.Domain.Tests.Shared.Mocks;
using Microsoft.EntityFrameworkCore;

namespace Cofoundry.Domain.Tests.ImageAssets.Commands;

[Collection(nameof(IntegrationTestFixtureCollection))]
public class AddImageAssetCommandHandlerTests
{
    const string UNIQUE_PREFIX = "AddIA ";

    private readonly IntegrationTestApplicationFactory _appFactory;

    public AddImageAssetCommandHandlerTests(
        IntegrationTestApplicationFactory appFactory
        )
    {
        _appFactory = appFactory;
    }

    [Fact]
    public async Task WhenMinimalData_Adds()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenMinimalData_Adds);

        using var app = _appFactory.Create();
        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var command = app.TestData.ImageAssets().CreateAddCommand(uniqueData);
        ConfigureMockImageService(app);

        await contentRepository
            .ImageAssets()
            .AddAsync(command);

        var dbContext = app.Services.GetRequiredService<CofoundryDbContext>();
        var imageAsset = await dbContext
            .ImageAssets
            .AsNoTracking()
            .Include(i => i.ImageAssetTags)
            .ThenInclude(t => t.Tag)
            .FilterById(command.OutputImageAssetId)
            .SingleOrDefaultAsync();

        using (new AssertionScope())
        {
            imageAsset.Should().NotBeNull();

            if (imageAsset != null)
            {
                imageAsset.Title.Should().Be(uniqueData);
                imageAsset.FileName.Should().Be(SlugFormatter.ToSlug(uniqueData));
                imageAsset.DefaultAnchorLocation.Should().BeNull();
                imageAsset.ImageAssetTags.Should().BeEmpty();
            }
        }
    }

    [Fact]
    public async Task WithAllData_Adds()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WithAllData_Adds);

        using var app = _appFactory.Create();
        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var command = app.TestData.ImageAssets().CreateAddCommand(uniqueData);
        command.Tags = [app.SeededEntities.TestTag.TagText, uniqueData];
        command.DefaultAnchorLocation = ImageAnchorLocation.BottomRight;
        ConfigureMockImageService(app);

        await contentRepository
            .ImageAssets()
            .AddAsync(command);

        var dbContext = app.Services.GetRequiredService<CofoundryDbContext>();
        var imageAsset = await dbContext
            .ImageAssets
            .AsNoTracking()
            .Include(i => i.ImageAssetTags)
            .ThenInclude(t => t.Tag)
            .FilterById(command.OutputImageAssetId)
            .SingleOrDefaultAsync();

        using (new AssertionScope())
        {
            imageAsset.Should().NotBeNull();

            if (imageAsset != null)
            {
                imageAsset.Title.Should().Be(uniqueData);
                imageAsset.DefaultAnchorLocation.Should().Be(ImageAnchorLocation.BottomRight);
                imageAsset.ImageAssetTags.Should().HaveCount(2);
                imageAsset.ImageAssetTags.Should().Contain(t => t.Tag.TagText == app.SeededEntities.TestTag.TagText);
                imageAsset.ImageAssetTags.Should().Contain(t => t.Tag.TagText == uniqueData);
            }
        }
    }

    [Fact]
    public async Task WhenAdded_ReturnsOutputId()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenAdded_ReturnsOutputId);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        imageAssetId.Should().BePositive();
    }

    [Fact]
    public async Task WhenAdded_SetsFileProperties()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenAdded_SetsFileProperties);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        var dbContext = app.Services.GetRequiredService<CofoundryDbContext>();
        var imageAsset = await dbContext
            .ImageAssets
            .AsNoTracking()
            .FilterById(imageAssetId)
            .SingleOrDefaultAsync();

        using (new AssertionScope())
        {
            imageAsset.Should().NotBeNull();

            if (imageAsset != null)
            {
                imageAsset.FileExtension.Should().Be(".jpg");
                imageAsset.FileSizeInBytes.Should().BePositive();
                imageAsset.FileNameOnDisk.Should().StartWith($"{imageAssetId}-");
                imageAsset.VerificationToken.Should().NotBeNullOrEmpty();
                imageAsset.WidthInPixels.Should().Be(80);
                imageAsset.HeightInPixels.Should().Be(80);
            }
        }
    }

    [Fact]
    public async Task WhenAdded_SetsAuditData()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenAdded_SetsAuditData);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        var dbContext = app.Services.GetRequiredService<CofoundryDbContext>();
        var imageAsset = await dbContext
            .ImageAssets
            .AsNoTracking()
            .FilterById(imageAssetId)
            .SingleOrDefaultAsync();

        using (new AssertionScope())
        {
            imageAsset.Should().NotBeNull();

            if (imageAsset != null)
            {
                imageAsset.CreateDate.Should().NotBeDefault();
                imageAsset.CreatorId.Should().BePositive();
                imageAsset.UpdateDate.Should().NotBeDefault();
                imageAsset.UpdaterId.Should().BePositive();
            }
        }
    }

    [Fact]
    public async Task WhenAdded_SendsMessage()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenAdded_SendsMessage);

        using var app = _appFactory.Create();
        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var command = app.TestData.ImageAssets().CreateAddCommand(uniqueData);
        ConfigureMockImageService(app);

        await contentRepository
            .ImageAssets()
            .AddAsync(command);

        app.Mocks
            .CountMessagesPublished<ImageAssetAddedMessage>(m => m.ImageAssetId == command.OutputImageAssetId)
            .Should().Be(1);
    }

    private static void ConfigureMockImageService(IntegrationTestApplication app)
    {
        if (app.Services.GetRequiredService<IImageAssetFileService>() is MockImageAssetFileService mockService)
        {
            mockService.WidthInPixels = 80;
            mockService.HeightInPixels = 80;
        }
    }
}
