using System.ComponentModel.DataAnnotations;

namespace Lab_5.Models;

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

    public List<Ticket> Tickets { get; set; } = new();
}

public class Passenger
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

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
    public List<Ticket> Tickets { get; set; } = new();
}

public class Ticket
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Оберіть пасажира")]
    public int PassengerId { get; set; }
    public Passenger? Passenger { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Оберіть поїзд")]
    public int TrainId { get; set; }
    public Train? Train { get; set; }

    [Range(1, 50, ErrorMessage = "Номер вагона має бути від 1 до 50")]
    public int CarriageNumber { get; set; } = 1;

    [Range(1, int.MaxValue, ErrorMessage = "Оберіть тип вагона")]
    public int CarriageTypeId { get; set; }
    public CarriageType? CarriageType { get; set; }

    [Required(ErrorMessage = "Вкажіть дату відправлення")]
    public string DepartureDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

    public decimal UrgencySurcharge { get; set; }

    public decimal TotalCost => (Train?.Destination?.BaseFare ?? 0) 
                              + (CarriageType?.Surcharge ?? 0) 
                              + UrgencySurcharge;
}