namespace RailwayTrain;

public class Train
{
    public Locomotive Locomotive { get; }

    public List<Wagon> Wagons { get; } = new List<Wagon>();

    public Train(Locomotive locomotive)
    {
        Locomotive = locomotive;
    }

    public void AddWagon(Wagon wagon)
    {
        Wagons.Add(wagon);
    }
    public int GetTotalPassengers()
    {
        return Wagons.Sum(w => w.Passengers);
    }
    public int GetTotalBaggage()
    {
        return Wagons.Sum(w => w.BaggageKg);
    }

    public void SortByComfort()
    {
        Wagons.Sort();
    }
    public List<Wagon> FindByPassengers(int min, int max)
    {
        return Wagons.Where(w => w.Passengers >= min && w.Passengers <= max).ToList();
    }
}
