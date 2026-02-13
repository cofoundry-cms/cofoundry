using Cofoundry.Domain.Data;
using Cofoundry.Domain.Tests.Shared.Mocks;
using Microsoft.EntityFrameworkCore;

namespace Cofoundry.Domain.Tests.ImageAssets.Commands;

[Collection(nameof(IntegrationTestFixtureCollection))]
public class UpdateImageAssetCommandHandlerTests
{
    const string UNIQUE_PREFIX = "UpdIA ";

    private readonly IntegrationTestApplicationFactory _appFactory;

    public UpdateImageAssetCommandHandlerTests(
        IntegrationTestApplicationFactory appFactory
        )
    {
        _appFactory = appFactory;
    }

    [Fact]
    public async Task WhenTitleUpdated_Updates()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenTitleUpdated_Updates);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var updateCommand = new UpdateImageAssetCommand()
        {
            ImageAssetId = imageAssetId,
            Title = uniqueData + " Updated"
        };

        await contentRepository
            .ImageAssets()
            .UpdateAsync(updateCommand);

        var dbContext = app.Services.GetRequiredService<CofoundryDbContext>();
        var imageAsset = await dbContext
            .ImageAssets
            .AsNoTracking()
            .FilterById(imageAssetId)
            .SingleOrDefaultAsync();

        using (new AssertionScope())
        {
            imageAsset.Should().NotBeNull();
            imageAsset?.Title.Should().Be(uniqueData + " Updated");
            imageAsset?.FileName.Should().Be(SlugFormatter.ToSlug(uniqueData + " Updated"));
        }
    }

    [Fact]
    public async Task WhenAnchorLocationUpdated_Persists()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenAnchorLocationUpdated_Persists);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var updateCommand = new UpdateImageAssetCommand()
        {
            ImageAssetId = imageAssetId,
            Title = uniqueData,
            DefaultAnchorLocation = ImageAnchorLocation.TopLeft
        };

        await contentRepository
            .ImageAssets()
            .UpdateAsync(updateCommand);

        var dbContext = app.Services.GetRequiredService<CofoundryDbContext>();
        var imageAsset = await dbContext
            .ImageAssets
            .AsNoTracking()
            .FilterById(imageAssetId)
            .SingleOrDefaultAsync();

        imageAsset?.DefaultAnchorLocation.Should().Be(ImageAnchorLocation.TopLeft);
    }

    [Fact]
    public async Task WhenTagsUpdated_UpdatesTags()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenTagsUpdated_UpdatesTags);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData, c =>
        {
            c.Tags = [app.SeededEntities.TestTag.TagText];
        });

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var newTag = uniqueData + " New";
        var updateCommand = new UpdateImageAssetCommand()
        {
            ImageAssetId = imageAssetId,
            Title = uniqueData,
            Tags = [newTag]
        };

        await contentRepository
            .ImageAssets()
            .UpdateAsync(updateCommand);

        var dbContext = app.Services.GetRequiredService<CofoundryDbContext>();
        var imageAsset = await dbContext
            .ImageAssets
            .AsNoTracking()
            .Include(i => i.ImageAssetTags)
            .ThenInclude(t => t.Tag)
            .FilterById(imageAssetId)
            .SingleOrDefaultAsync();

        using (new AssertionScope())
        {
            imageAsset.Should().NotBeNull();

            if (imageAsset != null)
            {
                imageAsset.ImageAssetTags.Should().HaveCount(1);
                imageAsset.ImageAssetTags.Should().Contain(t => t.Tag.TagText == newTag);
            }
        }
    }

    [Fact]
    public async Task WhenNotExists_Throws()
    {
        using var app = _appFactory.Create();
        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();

        var updateCommand = new UpdateImageAssetCommand()
        {
            ImageAssetId = -1,
            Title = UNIQUE_PREFIX + nameof(WhenNotExists_Throws)
        };

        await contentRepository
            .Awaiting(r => r.ImageAssets().UpdateAsync(updateCommand))
            .Should()
            .ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task WhenUpdated_SendsMessage()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenUpdated_SendsMessage);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var updateCommand = new UpdateImageAssetCommand()
        {
            ImageAssetId = imageAssetId,
            Title = uniqueData + " Updated"
        };

        await contentRepository
            .ImageAssets()
            .UpdateAsync(updateCommand);

        app.Mocks
            .CountMessagesPublished<ImageAssetUpdatedMessage>(m => m.ImageAssetId == imageAssetId)
            .Should().Be(1);
    }

    [Fact]
    public async Task WhenUpdatedWithoutFile_MessageHasFileChangedFalse()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenUpdatedWithoutFile_MessageHasFileChangedFalse);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var updateCommand = new UpdateImageAssetCommand()
        {
            ImageAssetId = imageAssetId,
            Title = uniqueData + " Updated"
        };

        await contentRepository
            .ImageAssets()
            .UpdateAsync(updateCommand);

        app.Mocks
            .CountMessagesPublished<ImageAssetUpdatedMessage>(m => m.ImageAssetId == imageAssetId && !m.HasFileChanged)
            .Should().Be(1);
    }

    [Fact]
    public async Task WhenPatchedViaContentRepository_Updates()
    {
        var uniqueData = UNIQUE_PREFIX + nameof(WhenPatchedViaContentRepository_Updates);

        using var app = _appFactory.Create();
        var imageAssetId = await app.TestData.ImageAssets().AddAsync(uniqueData);

        var contentRepository = app.Services.GetContentRepositoryWithElevatedPermissions();
        var patchedTitle = uniqueData + " Patched";

        await contentRepository
            .ImageAssets()
            .UpdateAsync(imageAssetId, c =>
            {
                c.Title = patchedTitle;
            });

        var dbContext = app.Services.GetRequiredService<CofoundryDbContext>();
        var imageAsset = await dbContext
            .ImageAssets
            .AsNoTracking()
            .FilterById(imageAssetId)
            .SingleOrDefaultAsync();

        imageAsset?.Title.Should().Be(patchedTitle);
    }
}
