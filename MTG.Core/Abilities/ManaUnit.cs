using MTG.Core.Enums;
using MTG.Core.Helper;

namespace MTG.Core.Abilities;

public abstract record ManaUnit(ManaRestriction ManaRestriction = ManaRestriction.None)
{
    public static ManaUnit Fixed(ManaType type, ManaRestriction restriction = ManaRestriction.None)
        => new FixedManaUnit(type, restriction);

    public static ManaUnit Choice(IReadOnlyList<ManaType> types, ManaRestriction restriction = ManaRestriction.None)
        => new ChoiceManaUnit(types, restriction);

    public static ManaUnit Dynamic(ManaDynamicType dynamicType, ManaRestriction restriction = ManaRestriction.None)
        => new DynamicManaUnit(dynamicType, restriction);

    public abstract bool CanPayFor(ManaType requiredColor);

    protected static string Format(ManaType mt) => mt switch
    {
        ManaType.White => "W",
        ManaType.Blue => "U",
        ManaType.Black => "B",
        ManaType.Red => "R",
        ManaType.Green => "G",
        ManaType.Colorless => "C",
        _ => "--- ERROR ---"
    };
}

public sealed record FixedManaUnit(
    ManaType ManaFixed,
    ManaRestriction ManaRestriction = ManaRestriction.None) : ManaUnit(ManaRestriction)
{
    public override bool CanPayFor(ManaType requiredColor)
        => requiredColor == ManaType.Colorless || ManaFixed == requiredColor;

    public override string ToString() => $"{{{Format(ManaFixed)}}}";
}

public sealed record ChoiceManaUnit(
    IReadOnlyList<ManaType> ManaChoice,
    ManaRestriction ManaRestriction = ManaRestriction.None) : ManaUnit(ManaRestriction)
{
    public override bool CanPayFor(ManaType requiredColor)
        => requiredColor == ManaType.Colorless || ManaChoice.Contains(requiredColor);

    public override string ToString() => $"{{{string.Join("|", ManaChoice.Select(Format))}}}";
}

public sealed record DynamicManaUnit(
    ManaDynamicType ManaDynamic,
    ManaRestriction ManaRestriction = ManaRestriction.None) : ManaUnit(ManaRestriction)
{
    public override bool CanPayFor(ManaType requiredColor)
    => requiredColor == ManaType.Colorless ? true : throw new NotImplementedException();

    public override string ToString() => $"{{{ManaDynamic}}}";
}