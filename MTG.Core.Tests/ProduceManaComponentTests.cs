using FluentAssertions;
using MTG.Core.Abilities;
using MTG.Core.Components.Logic;
using MTG.Core.Enums;

namespace MTG.Core.Tests;

public class ProduceManaComponentTests
{
    [Fact]
    public void Create_WithValidUnits_SetsPropertiesCorrectly()
    {
        var units = new List<ManaUnit> { ManaUnit.Fixed(ManaType.White) };

        var component = new ProduceManaComponent(units, RequiresTap: true);

        component.RequiresTap.Should().BeTrue();
        component.ManaUnits.Should().ContainSingle();

        var fixedUnit = component.ManaUnits[0].Should().BeOfType<FixedManaUnit>().Subject;
        fixedUnit.ManaFixed.Should().Be(ManaType.White);
    }

    [Fact]
    public void DefaultRequiresTap_IsTrue()
    {
        var component = new ProduceManaComponent([ManaUnit.Fixed(ManaType.Green)]);

        component.RequiresTap.Should().BeTrue();
        component.ManaUnits.Should().ContainSingle();
    }
}