using MTG.Core.Abilities;
using MTG.Core.Helper;

namespace MTG.Core.Components.Logic;

public record ProduceManaComponent(
    IReadOnlyList<ManaUnit> ManaUnits,
    bool RequiresTap = true) : ICardComponent;