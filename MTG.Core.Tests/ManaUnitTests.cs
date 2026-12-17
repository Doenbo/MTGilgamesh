using FluentAssertions;
using MTG.Core.Abilities;
using MTG.Core.Enums;

namespace MTG.Core.Tests;

public class ManaUnitTests
{
    // Basic Lands
    [Theory]
    [InlineData(ManaType.White)]
    [InlineData(ManaType.Blue)]
    [InlineData(ManaType.Black)]
    [InlineData(ManaType.Red)]
    [InlineData(ManaType.Green)]
    public void TestCreateFixedValid(ManaType input)
    {
        var unit = ManaUnit.Fixed(input);

        var fixedUnit = unit.Should().BeOfType<FixedManaUnit>().Subject;
        fixedUnit.ManaFixed.Should().Be(input);
        fixedUnit.ManaRestriction.Should().Be(ManaRestriction.None);
    }

    public static IEnumerable<object[]> ValidManaChoices =>
    [
        [new List<ManaType> { ManaType.Black, ManaType.Red }], // Badlands
        [new List<ManaType> { ManaType.White, ManaType.Blue, ManaType.Black }], // Arcane Sanctum
    ];

    [Theory]
    [MemberData(nameof(ValidManaChoices))]
    public void TestCreateChoiceValid(IReadOnlyList<ManaType> input)
    {
        var unit = ManaUnit.Choice(input);

        var choiceUnit = unit.Should().BeOfType<ChoiceManaUnit>().Subject;
        choiceUnit.ManaChoice.Should().BeEquivalentTo(input);
        choiceUnit.ManaRestriction.Should().Be(ManaRestriction.None);
    }

    [Theory]
    [InlineData(ManaDynamicType.CommanderColorIdentity)] // Command Tower
    [InlineData(ManaDynamicType.AnyColor)] // City of Brass
    [InlineData(ManaDynamicType.OpponentLandColor)] // Exotic Orchard
    public void TestCreateDynamicValid(ManaDynamicType input)
    {
        var unit = ManaUnit.Dynamic(input);

        var dynamicUnit = unit.Should().BeOfType<DynamicManaUnit>().Subject;
        dynamicUnit.ManaDynamic.Should().Be(input);
        dynamicUnit.ManaRestriction.Should().Be(ManaRestriction.None);
    }
}