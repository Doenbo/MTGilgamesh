using MTG.Core.Helper;

namespace MTG.Core.Components.Logic;

public record KeywordAbilityComponent(
    string Keyword,
    string? Parameter = null) : ICardComponent;