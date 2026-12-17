using MTG.Core.Abilities;
using MTG.Core.Cards;
using MTG.Core.Components;
using MTG.Core.Components.Logic;
using MTG.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MTG.Cards.Lands;

public class Plains : ICardDefinition
{
    public string Name => "Plains";

    public IReadOnlyList<ICardComponent> CreateComponents() =>
        [new ProduceManaComponent([ManaUnit.Fixed(ManaType.White)], RequiresTap: true)];
}