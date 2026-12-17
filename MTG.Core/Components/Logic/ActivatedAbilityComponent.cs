using MTG.Core.Abilities;
using MTG.Core.Helper;

namespace MTG.Core.Components.Logic;

public record ActivatedAbilityComponent(
    IReadOnlyList<IAbilityCost> Costs,
    IEffect Effect) : ICardComponent;