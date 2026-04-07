using Ganss.Xss;
using Markdig;
using MyRoadToMaster.Core.Interfaces.Services;

namespace MyRoadToMaster.Infrastructure.Services;

public class MarkdownService : IMarkdownService
{
    private readonly MarkdownPipeline _pipeline;
    private readonly HtmlSanitizer _sanitizer;

    public MarkdownService()
    {
        _pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .UsePipeTables()
            .UseTaskLists()
            .UseAutoLinks()
            .UseEmojiAndSmiley()
            .Build();

        _sanitizer = new HtmlSanitizer();
        _sanitizer.AllowedTags.Add("code");
        _sanitizer.AllowedTags.Add("pre");
        _sanitizer.AllowedAttributes.Add("class");
    }

    public string RenderToHtml(string markdown)
    {
        var rawHtml = Markdown.ToHtml(markdown, _pipeline);
        return _sanitizer.Sanitize(rawHtml);
    }
}
