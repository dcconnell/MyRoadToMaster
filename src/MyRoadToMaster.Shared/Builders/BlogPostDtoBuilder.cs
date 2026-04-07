using MyRoadToMaster.Shared.DTOs;

namespace MyRoadToMaster.Shared.Builders;

public class BlogPostDtoBuilder
{
    private readonly BlogPostDto _dto = new();

    public BlogPostDtoBuilder WithId(int id) { _dto.Id = id; return this; }
    public BlogPostDtoBuilder WithTitle(string title) { _dto.Title = title; return this; }
    public BlogPostDtoBuilder WithSlug(string slug) { _dto.Slug = slug; return this; }
    public BlogPostDtoBuilder WithHtmlContent(string html) { _dto.HtmlContent = html; return this; }
    public BlogPostDtoBuilder WithMarkdownContent(string markdown) { _dto.MarkdownContent = markdown; return this; }
    public BlogPostDtoBuilder WithCoverImageUrl(string? url) { _dto.CoverImageUrl = url; return this; }
    public BlogPostDtoBuilder WithStatus(string status) { _dto.Status = status; return this; }
    public BlogPostDtoBuilder WithPublishedAt(DateTime? publishedAt) { _dto.PublishedAt = publishedAt; return this; }
    public BlogPostDtoBuilder WithCreatedAt(DateTime createdAt) { _dto.CreatedAt = createdAt; return this; }
    public BlogPostDtoBuilder WithUpdatedAt(DateTime updatedAt) { _dto.UpdatedAt = updatedAt; return this; }
    public BlogPostDtoBuilder WithAuthor(string id, string displayName, string? avatarUrl, string role)
    {
        _dto.AuthorId = id;
        _dto.AuthorDisplayName = displayName;
        _dto.AuthorAvatarUrl = avatarUrl;
        _dto.AuthorRole = role;
        return this;
    }
    public BlogPostDtoBuilder WithCategory(string name, string slug)
    {
        _dto.CategoryName = name;
        _dto.CategorySlug = slug;
        return this;
    }
    public BlogPostDtoBuilder WithTags(List<string> tags) { _dto.Tags = tags; return this; }

    public BlogPostDto Build() => _dto;
}
