using MTG.Core.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace MTG.Core.Cards;

public interface ICardDefinition
{
    string Name { get; }
    IReadOnlyList<ICardComponent> CreateComponents();
}