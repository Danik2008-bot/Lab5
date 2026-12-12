namespace RailwayTrain;

public class CoupeWagon : Wagon
{
    public CoupeWagon(int number) : base(number)
    {
    }

    public override string Name => "Купе";

    public override int Passengers => 36;

    public override int BaggageKg => 1440;

    public override int Comfort => 3;
}
