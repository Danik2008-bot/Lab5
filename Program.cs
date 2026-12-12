using RailwayTrain;

Train train = new Train(new Locomotive("ЭП20", 7200));

train.AddWagon(new CoupeWagon(1));
train.AddWagon(new SeatedWagon(2));
train.AddWagon(new LuxuryWagon(3));
train.AddWagon(new PlatzkartWagon(4));
train.AddWagon(new CoupeWagon(5));

Console.WriteLine(train.Locomotive);
Console.WriteLine("Вагоны:");
foreach (Wagon wagon in train.Wagons)
{
    Console.WriteLine(wagon);
}

Console.WriteLine($"Всего пассажиров: {train.GetTotalPassengers()}");
Console.WriteLine($"Всего багажа: {train.GetTotalBaggage()} кг");

train.SortByComfort();
Console.WriteLine("\nПосле сортировки по комфорту:");
foreach (Wagon wagon in train.Wagons)
{
    Console.WriteLine(wagon);
}

Console.WriteLine("\nВагоны, где мест от 30 до 60:");
foreach (Wagon wagon in train.FindByPassengers(30, 60))
{
    Console.WriteLine(wagon);
}
