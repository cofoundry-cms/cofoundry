using Cofoundry.Domain;
using Cofoundry.Web;
using NSubstitute;

namespace Cofoundry.Web.Tests;

public class PageBlockRendererTests
{
    private static PageBlockRenderer CreateRenderer()
    {
        // Neither dependency is used by RenderPlaceholderBlock, which exercises
        // the AngleSharp-based html editing markup directly.
        return new PageBlockRenderer(
            Substitute.For<IPageBlockTypeViewFileLocator>(),
            Substitute.For<IRazorViewRenderer>());
    }

    [Fact]
    public void RenderPlaceholderBlock_WithoutMinHeight_AddsSiteViewerMarkup()
    {
        var renderer = CreateRenderer();

        var result = renderer.RenderPlaceholderBlock();

        result.Should().StartWith("<div");
        result.Should().Contain("class=\"cofoundry-sv__block-empty cofoundry-sv__block\"");
        result.Should().Contain("data-cms-page-region-block=\"\"");
        result.Should().NotContain("style=");
    }

    [Fact]
    public void RenderPlaceholderBlock_WithMinHeight_IncludesMinHeightStyle()
    {
        var renderer = CreateRenderer();

        var result = renderer.RenderPlaceholderBlock(200);

        result.Should().Contain("style=\"min-height:200px\"");
        result.Should().Contain("class=\"cofoundry-sv__block-empty cofoundry-sv__block\"");
        result.Should().Contain("data-cms-page-region-block=\"\"");
    }
}
