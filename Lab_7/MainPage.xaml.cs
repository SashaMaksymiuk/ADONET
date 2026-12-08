using Microsoft.EntityFrameworkCore;
using Lab_7.Models;

namespace Lab_7;

public partial class MainPage : ContentPage
{
    private List<Passenger> _passengers = new();
    private List<Train> _trains = new();
    private List<CarriageType> _carriageTypes = new();
    private int _editingTicketId = 0;

    public MainPage()
    {
        InitializeComponent();

        using var db = new AppDbContext();
        db.EnsureSeeded();

        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();

        _passengers = db.Passengers.ToList();
        _trains = db.Trains.Include(t => t.Destination).ToList();
        _carriageTypes = db.CarriageTypes.ToList();

        PassengerPicker.ItemsSource = _passengers;
        TrainPicker.ItemsSource = _trains;
        CarriageTypePicker.ItemsSource = _carriageTypes;

        var tickets = db.Tickets
            .Include(t => t.Passenger)
            .Include(t => t.CarriageType)
            .Include(t => t.Train)
                .ThenInclude(tr => tr!.Destination)
            .OrderBy(t => t.Id)
            .ToList();

        TicketsCollectionView.ItemsSource = tickets;
    }

    private void OnCreateClicked(object sender, EventArgs e)
    {
        _editingTicketId = 0;
        FormTitleLabel.Text = "Оформлення нового квитка";

        PassengerPicker.SelectedIndex = 0;
        TrainPicker.SelectedIndex = 0;
        CarriageTypePicker.SelectedIndex = 0;
        CarriageNumberEntry.Text = "1";
        DepartureDateEntry.Text = DateTime.Now.ToString("yyyy-MM-dd");
        UrgencyEntry.Text = "0";

        FormPanel.IsVisible = true;
    }

    private void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Ticket ticket)
        {
            _editingTicketId = ticket.Id;
            FormTitleLabel.Text = $"Редагування квитка №{ticket.Id}";

            PassengerPicker.SelectedItem = _passengers.FirstOrDefault(p => p.Id == ticket.PassengerId);
            TrainPicker.SelectedItem = _trains.FirstOrDefault(t => t.Id == ticket.TrainId);
            CarriageTypePicker.SelectedItem = _carriageTypes.FirstOrDefault(c => c.Id == ticket.CarriageTypeId);
            CarriageNumberEntry.Text = ticket.CarriageNumber.ToString();
            DepartureDateEntry.Text = ticket.DepartureDate;
            UrgencyEntry.Text = ticket.UrgencySurcharge.ToString();

            FormPanel.IsVisible = true;
        }
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        FormPanel.IsVisible = false;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (PassengerPicker.SelectedItem is not Passenger selectedPassenger ||
            TrainPicker.SelectedItem is not Train selectedTrain ||
            CarriageTypePicker.SelectedItem is not CarriageType selectedCarriageType)
        {
            await DisplayAlert("Помилка", "Оберіть пасажира, поїзд та тип вагона.", "ОК");
            return;
        }

        int.TryParse(CarriageNumberEntry.Text, out int carriageNum);
        decimal.TryParse(UrgencyEntry.Text?.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal urgency);

        using var db = new AppDbContext();

        if (_editingTicketId == 0)
        {
            var newTicket = new Ticket
            {
                PassengerId = selectedPassenger.Id,
                TrainId = selectedTrain.Id,
                CarriageTypeId = selectedCarriageType.Id,
                CarriageNumber = carriageNum > 0 ? carriageNum : 1,
                DepartureDate = string.IsNullOrWhiteSpace(DepartureDateEntry.Text) ? DateTime.Now.ToString("yyyy-MM-dd") : DepartureDateEntry.Text,
                UrgencySurcharge = urgency
            };
            db.Tickets.Add(newTicket);
        }
        else
        {
            var existing = db.Tickets.Find(_editingTicketId);
            if (existing != null)
            {
                existing.PassengerId = selectedPassenger.Id;
                existing.TrainId = selectedTrain.Id;
                existing.CarriageTypeId = selectedCarriageType.Id;
                existing.CarriageNumber = carriageNum > 0 ? carriageNum : 1;
                existing.DepartureDate = DepartureDateEntry.Text ?? existing.DepartureDate;
                existing.UrgencySurcharge = urgency;
            }
        }

        db.SaveChanges();
        FormPanel.IsVisible = false;
        LoadData();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Ticket ticket)
        {
            bool confirm = await DisplayAlert("Видалення", $"Видалити квиток №{ticket.Id} ({ticket.Passenger?.FullName})?", "Так", "Ні");
            if (!confirm) return;

            using var db = new AppDbContext();
            var item = db.Tickets.Find(ticket.Id);
            if (item != null)
            {
                db.Tickets.Remove(item);
                db.SaveChanges();
                LoadData();
            }
        }
    }
}