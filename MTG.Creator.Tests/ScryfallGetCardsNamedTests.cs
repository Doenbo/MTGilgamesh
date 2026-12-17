using FluentAssertions;
using MTG.Cards;
using MTG.Core.Cards;
using MTG.Core.Parsers;
using MTG.Scryfall._Getter;

namespace MTG.Creator.Tests;

public class ScryfallGetCardsNamedTests
{
    [Theory]
    [InlineData("Canopy Vista")]
    public async Task TestGetExactTestSpace(string name)
    {
        var cref = new CardRef() { Name = name };
        var sf = new ScryfallGetCardsNamed();
        var json = await sf.GetExact(cref);
        json.IsSuccess.Should().BeTrue();

        var converterResult = ScryfallCardConverter.Create(new ManaSymbolParser(), CardDefinitions.GetAll());
        converterResult.IsSuccess.Should().BeTrue();

        var act = await converterResult.Value.Convert(json.Value);
        act.IsSuccess.Should().BeTrue();
        act.Value.Name.Should().Be(name);
    }
}
