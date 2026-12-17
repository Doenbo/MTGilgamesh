using MTG.Core.Abilities;
using MTG.Core.Helper;

namespace MTG.Core.Components.Logic;

public record TriggeredAbilityComponent(
    ITriggerCondition Condition,
    IEffect Effect) : ICardComponent;