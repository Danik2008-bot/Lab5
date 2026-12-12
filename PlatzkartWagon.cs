namespace RailwayTrain;

public class PlatzkartWagon : Wagon
{
    public PlatzkartWagon(int number) : base(number)
    {
    }

    public override string Name => "Плацкарт";

    public override int Passengers => 54;

    public override int BaggageKg => 1620;

    public override int Comfort => 2;
}
