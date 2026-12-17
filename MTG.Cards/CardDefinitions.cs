using MTG.Core.Cards;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace MTG.Cards;

public static class CardDefinitions
{
    public static IReadOnlyList<ICardDefinition> GetAll(Assembly? additionalAssembly = null)
    {
        var assemblies = additionalAssembly is null
            ? [typeof(CardDefinitions).Assembly]
            : new[] { typeof(CardDefinitions).Assembly, additionalAssembly };

        return assemblies
            .Distinct()
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ICardDefinition).IsAssignableFrom(t))
            .Select(t => (ICardDefinition)Activator.CreateInstance(t)!)
            .ToList();
    }
}