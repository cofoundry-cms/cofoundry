using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Cofoundry.Core.Web;

namespace Cofoundry.Core.Tests;

public class AngleSharpHelperTests
{
    private static IDocument ParseDocument(string html)
    {
        var parser = new HtmlParser();
        return parser.ParseDocument(html);
    }

    [Fact]
    public void WrapChildren_WhenParentHasChildren_MovesChildrenIntoWrapper()
    {
        var document = ParseDocument("<div id='parent'><p>One</p><p>Two</p></div>");
        var parent = document.QuerySelector("#parent");
        var wrapper = document.CreateElement("section");

        AngleSharpHelper.WrapChildren(parent!, wrapper);

        parent!.Children.Length.Should().Be(1);
        parent.Children[0].Should().BeSameAs(wrapper);
        wrapper.Children.Length.Should().Be(2);
        wrapper.Children[0].TextContent.Should().Be("One");
        wrapper.Children[1].TextContent.Should().Be("Two");
    }

    [Fact]
    public void WrapChildren_WhenParentHasNoChildren_AppendsEmptyWrapper()
    {
        var document = ParseDocument("<div id='parent'></div>");
        var parent = document.QuerySelector("#parent");
        var wrapper = document.CreateElement("section");

        AngleSharpHelper.WrapChildren(parent!, wrapper);

        parent!.Children.Length.Should().Be(1);
        parent.Children[0].Should().BeSameAs(wrapper);
        wrapper.Children.Length.Should().Be(0);
    }

    [Fact]
    public void WrapChildren_WhenParentIsNull_DoesNothing()
    {
        var document = ParseDocument("<div></div>");
        var wrapper = document.CreateElement("section");

        var action = () => AngleSharpHelper.WrapChildren(null!, wrapper);

        action.Should().NotThrow();
    }

    [Fact]
    public void WrapChildren_WhenWrapperIsNull_Throws()
    {
        var document = ParseDocument("<div id='parent'></div>");
        var parent = document.QuerySelector("#parent");

        var action = () => AngleSharpHelper.WrapChildren(parent!, null!);

        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void MergeAttributes_WhenDictionaryIsNull_DoesNothing()
    {
        var document = ParseDocument("<div id='el'></div>");
        var element = document.QuerySelector("#el");

        var action = () => AngleSharpHelper.MergeAttributes(element!, null!);

        action.Should().NotThrow();
        element!.Attributes.Length.Should().Be(1);
    }

    [Fact]
    public void MergeAttributes_WithNonClassAttributes_SetsAttributes()
    {
        var document = ParseDocument("<div id='el'></div>");
        var element = document.QuerySelector("#el");

        AngleSharpHelper.MergeAttributes(element!, new Dictionary<string, string>
        {
            { "data-cms-page-block-title", "Text Block" },
            { "data-cms-version-block-id", "42" }
        });

        element!.GetAttribute("data-cms-page-block-title").Should().Be("Text Block");
        element.GetAttribute("data-cms-version-block-id").Should().Be("42");
    }

    [Fact]
    public void MergeAttributes_WithExistingAttribute_OverwritesValue()
    {
        var document = ParseDocument("<div id='el' data-cms-page-block-title='Old'></div>");
        var element = document.QuerySelector("#el");

        AngleSharpHelper.MergeAttributes(element!, new Dictionary<string, string>
        {
            { "data-cms-page-block-title", "New" }
        });

        element!.GetAttribute("data-cms-page-block-title").Should().Be("New");
    }

    [Fact]
    public void MergeAttributes_WithClassAttribute_MergesIntoClassList()
    {
        var document = ParseDocument("<div id='el' class='existing'></div>");
        var element = document.QuerySelector("#el");

        AngleSharpHelper.MergeAttributes(element!, new Dictionary<string, string>
        {
            { "class", "cofoundry-sv__block" }
        });

        element!.ClassList.Should().Contain("existing");
        element.ClassList.Should().Contain("cofoundry-sv__block");
    }

    [Fact]
    public void MergeCss_WithMultipleClasses_AddsEachClass()
    {
        var document = ParseDocument("<div id='el'></div>");
        var element = document.QuerySelector("#el");

        AngleSharpHelper.MergeCss(element!, "alpha beta  gamma");

        element!.ClassList.Should().BeEquivalentTo(new[] { "alpha", "beta", "gamma" });
    }

    [Fact]
    public void MergeCss_WithClassAlreadyPresent_DoesNotDuplicate()
    {
        var document = ParseDocument("<div id='el' class='alpha'></div>");
        var element = document.QuerySelector("#el");

        AngleSharpHelper.MergeCss(element!, "alpha beta");

        element!.ClassList.Should().BeEquivalentTo(new[] { "alpha", "beta" });
    }
}
