using MTG.Core.Abilities;
using MTG.Core.Cards;
using MTG.Core.Components;
using MTG.Core.Components.Logic;
using MTG.Core.Enums;

namespace MTG.Cards.Creatures;

public sealed class LlanowarElves : ICardDefinition
{
    public string Name => "Llanowar Elves";

    public IReadOnlyList<ICardComponent> CreateComponents() =>
    [
        new ProduceManaComponent([ManaUnit.Fixed(ManaType.Green)], RequiresTap: true)
    ];
}