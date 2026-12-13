using System.Collections.ObjectModel;
using PRG_MAUI_Car_Register.Model;
using PRG_MAUI_Car_Register.Services;

namespace PRG_MAUI_Car_Register.ViewModel
{
    // ViewModel för listan med kategorifilter
    public class VehicleListPageViewModel : BindableObject
    {
        private const string AllCategories = "Alla";
        private readonly VehicleService vehicleService;

        public ObservableCollection<Vehicle> FilteredVehicles { get; } = new();

        private string selectedCategory = AllCategories;
        public string SelectedCategory
        {
            get => selectedCategory;
            set
            {
                if (value is null || value == selectedCategory) return;
                selectedCategory = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        public VehicleListPageViewModel(VehicleService vehicleService)
        {
            this.vehicleService = vehicleService;
            // Uppdatera listan när ett nytt fordon registreras
            vehicleService.Vehicles.CollectionChanged += (s, e) => ApplyFilter();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            FilteredVehicles.Clear();

            foreach (var vehicle in vehicleService.Vehicles)
            {
                if (SelectedCategory == AllCategories || vehicle.VehicleTypeName == SelectedCategory)
                    FilteredVehicles.Add(vehicle);
            }
        }
    }
}
