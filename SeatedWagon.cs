namespace RailwayTrain;

public class SeatedWagon : Wagon
{
    public SeatedWagon(int number) : base(number)
    {
    }

    public override string Name => "Сидячий";

    public override int Passengers => 80;

    public override int BaggageKg => 1600;

    public override int Comfort => 1;
}
