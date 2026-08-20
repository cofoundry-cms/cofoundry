using Cofoundry.Core.Web;
using Cofoundry.Core.Web.Internal;

namespace Cofoundry.Core.Tests;

public class HtmlSanitizerTests
{
    private static IHtmlSanitizer CreateSanitizer()
    {
        return new HtmlSanitizer(new DefaultHtmlSanitizationRuleSetFactory());
    }

    [Fact]
    public void Sanitize_WhenSourceIsNull_ReturnsNull()
    {
        var sanitizer = CreateSanitizer();

        var result = sanitizer.Sanitize((string?)null);

        result.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Sanitize_WhenSourceIsWhitespace_ReturnsEmptyString(string source)
    {
        var sanitizer = CreateSanitizer();

        var result = sanitizer.Sanitize(source);

        result.Should().Be(string.Empty);
    }

    [Fact]
    public void Sanitize_WithScriptTag_RemovesScript()
    {
        var sanitizer = CreateSanitizer();

        var result = sanitizer.Sanitize("<p>Hello</p><script>alert('xss')</script>");

        result.Should().Contain("<p>Hello</p>");
        result.Should().NotContain("script");
        result.Should().NotContain("alert");
    }

    [Fact]
    public void Sanitize_WithOnClickAttribute_RemovesAttribute()
    {
        var sanitizer = CreateSanitizer();

        var result = sanitizer.Sanitize("<p onclick=\"alert('xss')\">Hello</p>");

        result.Should().NotContain("onclick");
        result.Should().Contain("Hello");
    }

    [Fact]
    public void Sanitize_WithPermittedTagsAndAttributes_PreservesContent()
    {
        var sanitizer = CreateSanitizer();

        var result = sanitizer.Sanitize("<p class=\"intro\">Hello <strong>world</strong></p>");

        result.Should().Contain("<p class=\"intro\">");
        result.Should().Contain("<strong>world</strong>");
    }

    [Fact]
    public void Sanitize_WithMathAnnotationXmlHtmlIntegrationPoint_DoesNotBypassSanitization()
    {
        // Regression test for CVE-2026-54570 (AngleSharp < 1.5.0): a <math><annotation-xml>
        // integration point could be used to smuggle a <script> tag past the sanitizer.
        var sanitizer = CreateSanitizer();

        var result = sanitizer.Sanitize(
            "<math><annotation-xml encoding=\"text/html\"><script>alert('xss')</script></annotation-xml></math>");

        result.Should().NotContain("<script");
        result.Should().NotContain("alert");
    }

    [Fact]
    public void StripHtml_WithTags_RemovesTagsOnly()
    {
        var sanitizer = CreateSanitizer();

        var result = sanitizer.StripHtml("<p>Hello <strong>world</strong></p>");

        result.Should().Be("Hello world");
    }

    [Fact]
    public void StripHtml_WhenSourceIsNull_ReturnsNull()
    {
        var sanitizer = CreateSanitizer();

        var result = sanitizer.StripHtml((string?)null);

        result.Should().BeNull();
    }
}
