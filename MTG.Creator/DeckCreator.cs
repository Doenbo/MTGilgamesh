using MTG.Cards;
using MTG.Core.Cards;
using MTG.Core.Decks;
using MTG.Core.Helper;
using MTG.Core.Parsers;
using MTG.Resources.Archidekt;
using MTG.Resources.Enums;

namespace MTG.Creator;

public class DeckCreator
{
    private readonly CardCreator _cardCreator;

    private DeckCreator(CardCreator cardCreator)
    {
        _cardCreator = cardCreator;
    }

    public static Result<DeckCreator> Create()
    {
        var cardCreatorResult = CardCreator.Create();
        if (cardCreatorResult.IsFailure)
            return cardCreatorResult.ToFailure<DeckCreator>();

        return Result<DeckCreator>.Success(new DeckCreator(cardCreatorResult.Value));
    }

    public async Task<Result<ICommanderDeck>> CreateCommanderPrecon(CommanderPrecon cp)
    {
        var cardrefs = ArchidektDeckImporter.ImportCommanderPrecon(cp);
        if (cardrefs.IsFailure)
            return cardrefs.ToFailure<ICommanderDeck>();

        return await CreateDeck(cardrefs.Value);
    }

    public async Task<Result<ICommanderDeck>> CreateCommanderDeckFromText(string path)
    {
        var cardrefs = ArchidektDeckImporter.ImportDeckFromText(path);
        if (cardrefs.IsFailure)
            return cardrefs.ToFailure<ICommanderDeck>();

        return await CreateDeck(cardrefs.Value);
    }

    private async Task<Result<ICommanderDeck>> CreateDeck(List<CardRef> cardrefs)
    {
        List<ICard> cards = [], tokens = [], commander = [];

        foreach (var cardref in cardrefs)
        {
            var cardResult = await _cardCreator.GetByExactName(cardref);
            if (cardResult.IsFailure)
                return cardResult.ToFailure<ICommanderDeck>();

            foreach (var token in cardResult.Value.AllParts)
            {
                var tokenResult = await _cardCreator.GetById(token);
                if (tokenResult.IsFailure)
                    return tokenResult.ToFailure<ICommanderDeck>();
                tokens.Add(tokenResult.Value);
            }

            for (int i = 0; i < cardref.Quantity; i++)
            {
                if (cardref.Type.Contains("Commander", StringComparison.OrdinalIgnoreCase))
                    commander.Add(cardResult.Value);
                else
                    cards.Add(cardResult.Value);
            }
        }

        var args = new CommanderDeckCreationArgs
        {
            Cards = cards,
            Tokens = tokens,
            Commander = commander,
        };

        var deck = CommanderDeckFactory.Create(args);
        if (deck.IsFailure)
            return deck.ToFailure<ICommanderDeck>();

        return Result<ICommanderDeck>.Success(deck.Value);
    }
}