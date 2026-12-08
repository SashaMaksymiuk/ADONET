namespace Lab_7.Models;

public class Destination
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double DistanceKm { get; set; }
    public decimal BaseFare { get; set; }

    public List<Train> Trains { get; set; } = new();
}

public class CarriageType
{
    public int Id { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public decimal Surcharge { get; set; }

    public string DisplayTitle => $"{TypeName} (+{Surcharge:F2} грн)";
    public List<Ticket> Tickets { get; set; } = new();
}

public class Passenger
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public string DisplayTitle => $"{FullName} ({Phone})";
    public List<Ticket> Tickets { get; set; } = new();
}

public class Train
{
    public int Id { get; set; }
    public string TrainNumber { get; set; } = string.Empty;
    public string TrainType { get; set; } = string.Empty;
    public int DestinationId { get; set; }
    public string DepartureTime { get; set; } = string.Empty;
    public string ArrivalTime { get; set; } = string.Empty;

    public Destination? Destination { get; set; }
    public string DisplayTitle => $"№{TrainNumber} ({TrainType}) -> {Destination?.Name}";
    public List<Ticket> Tickets { get; set; } = new();
}

public class Ticket
{
    public int Id { get; set; }
    public int PassengerId { get; set; }
    public Passenger? Passenger { get; set; }

    public int TrainId { get; set; }
    public Train? Train { get; set; }

    public int CarriageNumber { get; set; }
    public int CarriageTypeId { get; set; }
    public CarriageType? CarriageType { get; set; }

    public string DepartureDate { get; set; } = string.Empty;
    public decimal UrgencySurcharge { get; set; }

    public decimal TotalCost => (Train?.Destination?.BaseFare ?? 0)
                              + (CarriageType?.Surcharge ?? 0)
                              + UrgencySurcharge;

    // Властивості для відображення в картці MAUI
    public string HeaderText => $"Квиток №{Id} — {Passenger?.FullName}";
    public string RouteText => $"Поїзд №{Train?.TrainNumber} ({Train?.TrainType}) до ст. {Train?.Destination?.Name}";
    public string DetailsText => $"Вагон №{CarriageNumber} ({CarriageType?.TypeName}) | Дата: {DepartureDate} ({Train?.DepartureTime}–{Train?.ArrivalTime})";
    public string CostText => $"Разом: {TotalCost:F2} грн (База: {Train?.Destination?.BaseFare:F2} + Вагон: {CarriageType?.Surcharge:F2} + Терм.: {UrgencySurcharge:F2})";
}