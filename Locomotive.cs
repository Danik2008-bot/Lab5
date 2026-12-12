namespace RailwayTrain;

public class Locomotive
{
    public string Model { get; }

    public int PowerKw { get; }

    public Locomotive(string model, int powerKw)
    {
        Model = model;
        PowerKw = powerKw;
    }

    public override string ToString()
    {
        return $"Локомотив {Model}, мощность {PowerKw} кВт";
    }
}
