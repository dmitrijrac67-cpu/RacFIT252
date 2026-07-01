using Xunit;
using task04;

public class SpaceshipTests
{
    [Fact]
    public void Cruiser_ShouldHaveCorrectStats()
    {
        ISpaceship cruiser = new Cruiser();
        Assert.Equal(50, cruiser.Speed);
        Assert.Equal(100, cruiser.FirePower);
        Assert.Null(Record.Exception(() => cruiser.MoveForward()));
        Assert.Null(Record.Exception(() => cruiser.Rotate(30)));
        Assert.Null(Record.Exception(() => cruiser.Fire()));
    }
    [Fact]
    public void Fighter_ShouldHaveCorrectStats()
    {
        ISpaceship fighter = new Fighter();
        Assert.Equal(75, fighter.Speed);
        Assert.Equal(150, fighter.FirePower);
        Assert.Null(Record.Exception(() => fighter.MoveForward()));
        Assert.Null(Record.Exception(() => fighter.Rotate(30)));
        Assert.Null(Record.Exception(() => fighter.Fire()));
    }

    [Fact]
    public void Fighter_ShouldBeFasterThanCruiser()
    {
        var fighter = new Fighter();
        var cruiser = new Cruiser();
        Assert.True(fighter.Speed > cruiser.Speed);
        Assert.True(fighter.FirePower > cruiser.FirePower);
    }
}
