namespace RailwayTrain;

public abstract class Wagon : ICarrier, IComparable<Wagon>
{
    public int Number { get; }

    public abstract string Name { get; }

    public abstract int Passengers { get; }

    public abstract int BaggageKg { get; }

    public abstract int Comfort { get; }

    protected Wagon(int number)
    {
        Number = number;
    }

    public int CompareTo(Wagon? other)
    {
        if (other == null)
        {
            return 1;
        }

        return Comfort.CompareTo(other.Comfort);
    }

    public override string ToString()
    {
        return $"№{Number} {Name}: комфорт {Comfort}, мест {Passengers}, багаж {BaggageKg} кг";
    }
}
