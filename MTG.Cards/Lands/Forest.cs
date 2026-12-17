using MTG.Core.Abilities;
using MTG.Core.Cards;
using MTG.Core.Components;
using MTG.Core.Components.Logic;
using MTG.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MTG.Cards.Lands;

public class Forest : ICardDefinition
{
    public string Name => "Forest";

    public IReadOnlyList<ICardComponent> CreateComponents() =>
        [new ProduceManaComponent([ManaUnit.Fixed(ManaType.Green)], RequiresTap: true)];
}