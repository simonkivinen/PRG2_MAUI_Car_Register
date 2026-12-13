using System.Collections.ObjectModel;
using System.Windows.Input;
using PRG_MAUI_Car_Register.Model;

namespace PRG_MAUI_Car_Register.ViewModel
{
    public class MainPageViewModel : BindableObject
    {
        private ObservableCollection<Vehicle> VehiclesList = new ObservableCollection<Vehicle>();
        public ObservableCollection<Vehicle> vehiclesList
        {
            get => vehiclesList;
            set => vehiclesList = value;
        }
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
        private int year;
        public int Year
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
        public MainPageViewModel()
        {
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
                    _ => throw new InvalidOperationException("Ogiltig fordonstyp")
                };

                vehicle.RegistrationNumber = RegistrationNumber;
                vehicle.Manufacturer = Manufacturer;
                vehicle.Model = Model;
                _=!int.TryParse(Year.ToString(), out int persedYear)
                    ? throw new ArgumentException("Årsmodell måste vara ett heltal")
                    : vehicle.Year = persedYear;
                VehiclesList.Add(vehicle);

                RegistrationNumber = string.Empty;
                Manufacturer = string.Empty;
                Model = string.Empty;
                Year = 0;
            }
            catch (Exception ex)
            {
                Shell.Current.DisplayAlert("Fel", ex.Message, "OK");
            }
            
            
        }
    }
}