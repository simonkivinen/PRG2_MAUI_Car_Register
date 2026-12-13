using System.Windows.Input;
using PRG_MAUI_Car_Register.Model;
using PRG_MAUI_Car_Register.Services;

namespace PRG_MAUI_Car_Register.ViewModel
{
    // ViewModel för registreringssidan
    public class MainPageViewModel : BindableObject
    {
        private readonly VehicleService vehicleService;

        private string registrationNumber = string.Empty;
        public string RegistrationNumber
        {
            get => registrationNumber;
            set
            {
                registrationNumber = value;
                OnPropertyChanged();
            }
        }

        private string manufacturer = string.Empty;
        public string Manufacturer
        {
            get => manufacturer;
            set
            {
                manufacturer = value;
                OnPropertyChanged();
            }
        }

        private string model = string.Empty;
        public string Model
        {
            get => model;
            set
            {
                model = value;
                OnPropertyChanged();
            }
        }

        private string year = string.Empty;
        public string Year
        {
            get => year;
            set
            {
                year = value;
                OnPropertyChanged();
            }
        }

        private int selectedTypeIndex = 0;
        public int SelectedTypeIndex
        {
            get => selectedTypeIndex;
            set
            {
                selectedTypeIndex = value;
                OnPropertyChanged();
            }
        }

        public ICommand RegisterCommand { get; }

        public MainPageViewModel(VehicleService vehicleService)
        {
            this.vehicleService = vehicleService;
            RegisterCommand = new Command(RegisterVehicle);
        }

        private void RegisterVehicle()
        {
            try
            {
                Vehicle vehicle = SelectedTypeIndex switch
                {
                    0 => new Car(),
                    1 => new Motorcycle(),
                    2 => new Truck(),
                    _ => throw new ArgumentException("Välj en fordonstyp.")
                };

                vehicle.RegistrationNumber = RegistrationNumber;
                vehicle.Manufacturer = Manufacturer;
                vehicle.Model = Model;

                if (!int.TryParse(Year, out int parsedYear))
                    throw new ArgumentException("Årsmodell måste vara ett heltal.");
                vehicle.Year = parsedYear;

                vehicleService.Add(vehicle);
                ClearFields();
            }
            catch (ArgumentException ex)
            {
                Shell.Current.DisplayAlert("Fel", ex.Message, "OK");
            }
        }

        private void ClearFields()
        {
            RegistrationNumber = string.Empty;
            Manufacturer = string.Empty;
            Model = string.Empty;
            Year = string.Empty;
        }
    }
}
