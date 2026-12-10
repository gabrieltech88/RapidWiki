using RapidWiki.Application.Gmuds;

namespace RapidWiki.Application.GetGmuds;

public record GetGmudsResult
{
    required public int Page { get; init; }
    required public int PageSize { get; init; }
    required public int TotalItems { get; init; }
    required public IReadOnlyCollection<GmudListItemDto> Items { get; init; } = [];
}
