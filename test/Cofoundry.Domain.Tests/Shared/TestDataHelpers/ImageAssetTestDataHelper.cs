using Cofoundry.Domain.Tests.Shared.Mocks;

namespace Cofoundry.Domain.Tests;

/// <summary>
/// Used to make it easier to create or reference image
/// assets in test fixtures.
/// </summary>
public class ImageAssetTestDataHelper
{
    private readonly IServiceProvider _serviceProvider;

    public ImageAssetTestDataHelper(
        IServiceProvider serviceProvider
        )
    {
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// Creates a valid <see cref="AddImageAssetCommand"/> using
    /// an embedded test image file.
    /// </summary>
    /// <param name="uniqueData">
    /// Unique data to use as the title for the asset.
    /// </param>
    public AddImageAssetCommand CreateAddCommand(string uniqueData)
    {
        var command = new AddImageAssetCommand()
        {
            Title = uniqueData,
            File = new EmbeddedResourceFileSource(
                typeof(ImageAssetTestDataHelper).Assembly,
                "Cofoundry.Domain.Tests.Shared.SeedData.Images",
                "Test jpg 80x80.jpg"
            )
        };

        return command;
    }

    /// <summary>
    /// Adds a new image asset using the specified unique data as the
    /// title and returns the new <see cref="ImageAsset.ImageAssetId"/>.
    /// </summary>
    /// <param name="uniqueData">
    /// Unique data to use as the title for the asset.
    /// </param>
    /// <param name="configuration">
    /// Optional additional configuration action to modify the
    /// <see cref="AddImageAssetCommand"/> before it is executed.
    /// </param>
    public async Task<int> AddAsync(
        string uniqueData,
        Action<AddImageAssetCommand>? configuration = null
        )
    {
        var command = CreateAddCommand(uniqueData);
        configuration?.Invoke(command);

        using var scope = _serviceProvider.CreateScope();
        ConfigureMockImageService(scope.ServiceProvider);

        var contentRepository = scope
            .ServiceProvider
            .GetRequiredService<IAdvancedContentRepository>()
            .WithElevatedPermissions();

        return await contentRepository
            .ImageAssets()
            .AddAsync(command);
    }

    private static void ConfigureMockImageService(IServiceProvider serviceProvider)
    {
        if (serviceProvider.GetRequiredService<IImageAssetFileService>() is MockImageAssetFileService mockService)
        {
            mockService.WidthInPixels = 80;
            mockService.HeightInPixels = 80;
        }
    }
}
