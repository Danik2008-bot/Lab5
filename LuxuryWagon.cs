namespace RailwayTrain;

public class LuxuryWagon : Wagon
{
    public LuxuryWagon(int number) : base(number)
    {
    }

    public override string Name => "СВ";

    public override int Passengers => 18;

    public override int BaggageKg => 1080;

    public override int Comfort => 4;
}
