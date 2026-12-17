using MTG.Core.Abilities;
using MTG.Core.Cards;
using MTG.Core.Components;
using MTG.Core.Enums;
using MTG.Core.Helper;
using MTG.Core.Parsers;
using MTG.Core.Properties;
using MTG.Scryfall.API.Cards;
using MTG.Scryfall.Helper;
using System.Text.Json;

namespace MTG.Creator;

public class ScryfallCardConverter : IScryfallCardConverter
{
    private readonly IManaSymbolParser _manaParser;
    private readonly IReadOnlyDictionary<string, ICardDefinition> _definitionsByName;

    private ScryfallCardConverter(
        IManaSymbolParser manaParser,
        IReadOnlyDictionary<string, ICardDefinition> definitionsByName)
    {
        _manaParser = manaParser;
        _definitionsByName = definitionsByName;
    }

    public static Result<ScryfallCardConverter> Create(
        IManaSymbolParser manaParser,
        IEnumerable<ICardDefinition> definitions)
    {
        if (manaParser is null)
            return Result<ScryfallCardConverter>.Failure("ScryfallCardConverter creation failed: 'manaParser' cannot be null!");

        if (definitions is null)
            return Result<ScryfallCardConverter>.Failure("ScryfallCardConverter creation failed: 'definitions' cannot be null!");

        var dict = new Dictionary<string, ICardDefinition>(StringComparer.OrdinalIgnoreCase);
        foreach (var definition in definitions)
        {
            if (definition is null)
                return Result<ScryfallCardConverter>.Failure("Card definition entry cannot be null!");

            if (!dict.TryAdd(definition.Name, definition))
                return Result<ScryfallCardConverter>.Failure($"Duplicate card definition for '{definition.Name}'!");
        }

        return Result<ScryfallCardConverter>.Success(new ScryfallCardConverter(manaParser, dict));
    }

    public async Task<Result<ICard>> DoubleConvert(JsonString json)
    {

        if (json == null || string.IsNullOrEmpty(json.Value))
            return Result<ICard>.Failure("JSon can't be null or empty!");

        var sfCard = await Convert(json);
        if (sfCard.IsFailure)
            return sfCard.ToFailure<ICard>();

        var card = await Convert(sfCard.Value);
        return card.IsSuccess ? card : card.ToFailure<ICard>();
    }

    public async Task<Result<ScryfallCard>> Convert(JsonString json)
    {
        if (json == null || string.IsNullOrEmpty(json.Value))
            return Result<ScryfallCard>.Failure("JSon can't be null or empty!");

        ScryfallCard? sfCard;
        try
        {
            sfCard = JsonSerializer.Deserialize<ScryfallCard>(json.Value);
        }
        catch (Exception ex)
        {
            return Result<ScryfallCard>.Failure($"Cannot deserialize string: {ex}");
        }
        return sfCard == null ? Result<ScryfallCard>.Failure($"Deserializing result is null!") :
                                Result<ScryfallCard>.Success(sfCard);
    }

    private Result<ICardFace> CreateCardFace(
        string name, string typeline, string? oracleText, string? manaCost, float cmc, List<string>? colors,
        List<string>? colorIndicator, string? power, string? toughness, string? defense, string? loyalty)
    {
        var components = new List<ICardComponent>();

        // TypeLine
        var typelineres = TypeLine.Create(typeline);
        if (typelineres.IsFailure)
            return typelineres.ToFailure<ICardFace>();

        // ManaCost
        var manaCostComponent = ManaCostComponent.Create(manaCost);
        if (manaCostComponent.IsFailure)
            return manaCostComponent.ToFailure<ICardFace>();

        components.AddRange(manaCostComponent.Value);

        // CMC
        var cmcres = manaCostComponent.Value.GetCMC();
        if (cmcres.IsFailure)
            return cmcres.ToFailure<ICardFace>();
        if (cmc != -1 && cmc.IsNotEqualTo(cmcres.Value))
            return Result<ICardFace>.Failure($"CMCs do not match for the card {name}!");

        // Color
        var colorComponent = ColorComponent.Create(_manaParser, colors, colorIndicator);
        if (colorComponent.IsFailure)
            return colorComponent.ToFailure<ICardFace>();
        components.AddRange(colorComponent.Value);

        // Type Components
        if (typelineres.Value.IsCreature())
        {
            var creature = CreatureComponent.Create(power, toughness);
            if (creature.IsFailure)
                return creature.ToFailure<ICardFace>();

            components.AddRange(creature.Value);
        }

        if (typelineres.Value.IsBattle())
        {
            var battle = BattleComponent.Create(defense);
            if (battle.IsFailure)
                return battle.ToFailure<ICardFace>();

            components.AddRange(battle.Value);
        }

        if (typelineres.Value.IsPlaneswalker())
        {
            var planeswalker = PlaneswalkerComponent.Create(loyalty);
            if (planeswalker.IsFailure)
                return planeswalker.ToFailure<ICardFace>();

            components.AddRange(planeswalker.Value);
        }

        // Logic Components
        if (_definitionsByName.TryGetValue(name, out var definition))
        {
            components.AddRange(definition.CreateComponents());
        }

        var args = new CardFaceCreationArgs
        {
            Name = name,
            TypeLine = typelineres.Value,
            OracleText = oracleText ?? string.Empty,
            Components = components,
        };

        var cardfaceres = CardFaceFactory.Create(args);
        if (cardfaceres.IsFailure)
            return cardfaceres.ToFailure<ICardFace>();

        return Result<ICardFace>.Success(cardfaceres.Value);
    }

    public async Task<Result<ICard>> Convert(ScryfallCard dto)
    {
        if (dto.Object != "card")
            return Result<ICard>.Failure("Object is not a card!");

        //All Parts
        List<CardRef> allParts = [];
        if (dto.AllParts is not null)
        {
            foreach (var part in dto.AllParts.Where(p => p.Id != dto.Id) ?? [])
            {
                //Components
                if (!Enum.TryParse(Conversions.ToCamelCase(part.Component), out ComponentRole eComponent))
                    return Result<ICard>.Failure($"Component: Could not parse {part.Component} to Component enum!");

                //for now, we only accept Tokens
                if (eComponent != ComponentRole.Token)
                    continue;

                allParts.Add(new CardRef() { Quantity = 1, Id = new Guid(part.Id) });
            }
        }

        //Create Faces
        var cardFaces = new List<ICardFace>();
        var amountFaces = dto.CardFaces == null ? 1 : dto.CardFaces.Count;
        for (var i = 0; i < amountFaces; i++)
        {
            if (dto.CardFaces == null) //Single Faced
            {
                var noFace = CreateCardFace(dto.Name, dto.TypeLine, dto.OracleText, dto.ManaCost,
                                            dto.CMC, dto.Colors, dto.ColorIndicator, dto.Power, dto.Toughness,
                                            dto.Defense, dto.Loyalty);
                if (noFace.IsFailure)
                    return noFace.ToFailure<ICard>();

                cardFaces.Add(noFace.Value);
            }
            else //Multi Faces
            {
                var cardFace = dto.CardFaces[i];
                if (cardFace == null || cardFace.Object != "card_face")
                    return Result<ICard>.Failure("Object is not a card face!");

                var iFace = CreateCardFace(cardFace.Name, cardFace.TypeLine, cardFace.OracleText, cardFace.ManaCost,
                                           cardFace.CMC ?? -1, cardFace.Colors, cardFace.ColorIndicator,
                                           cardFace.Power, cardFace.Toughness, cardFace.Defense, cardFace.Loyalty);
                if (iFace.IsFailure)
                    return iFace.ToFailure<ICard>();

                cardFaces.Add(iFace.Value);
            }
        }

        //Color
        var identityResult = _manaParser.ParseColorStrings(dto.ColorIdentity);
        if (identityResult.IsFailure)
            return identityResult.ToFailure<ICard>();

        //Legalities
        var legalities = new Dictionary<Format, Legality>();
        foreach (var sLegality in dto.Legalities.ToList())
        {
            if (!Enum.TryParse(Conversions.ToCamelCase(sLegality.Key), out Format eFormat))
                return Result<ICard>.Failure($"Format: Could not parse {sLegality.Key} to Format enum!");

            if (!Enum.TryParse(Conversions.ToCamelCase(sLegality.Value), out Legality eLegality))
                return Result<ICard>.Failure($"Legality: Could not parse {sLegality.Value} to Legality enum!");

            legalities.Add(eFormat, eLegality);
        }

        //Image Uris
        var imageUris = new Dictionary<ImageSize, Uri>();
        if (dto.ImageUris != null)
        {
            foreach (var sImageUri in dto.ImageUris.ToList())
            {
                if (!Enum.TryParse(Conversions.ToCamelCase(sImageUri.Key), out ImageSize eImageUri))
                    return Result<ICard>.Failure($"Uri: Could not parse {sImageUri.Key} to Uri enum!");
                imageUris.Add(eImageUri, new Uri(sImageUri.Value));
            }
        }

        //Layout
        if (!Enum.TryParse(Conversions.ToCamelCase(dto.Layout), out Layout eLayout))
            return Result<ICard>.Failure($"Layout: Could not parse {dto.Layout} to Layout enum!");

        //Rarity
        if (!Enum.TryParse(Conversions.ToCamelCase(dto.Rarity), out Rarity eRarity))
            return Result<ICard>.Failure($"Rarity: Could not parse {dto.Rarity} to Rarity enum!");

        var args = new CardCreationArgs
        {
            ColorIdentity = identityResult.Value,
            CardFaces = cardFaces,
            AllParts = allParts,
            Set = dto.Set,
            CollectorNumber = dto.CollectorNumber,
            Lang = dto.Lang,
            SetName = dto.SetName,
            Id = new Guid(dto.Id),
            //Component = eComponent, //not needed anymore?
            Layout = eLayout,
            Rarity = eRarity,
            Legalities = legalities,
            ImageUris = imageUris,
        };

    //Finally Create the Card
    var cardres = CardFactory.Create(args);
        if (cardres.IsFailure)
            return cardres.ToFailure<ICard>();
        var card = cardres.Value;

        return Result<ICard>.Success(card);
    }
}
