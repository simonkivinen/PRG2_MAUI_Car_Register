using System.Windows.Input;
using PRG_MAUI_Car_Register.Services;

namespace PRG_MAUI_Car_Register.ViewModel
{
    // ViewModel för söksidan
    public class SearchPageViewModel : BindableObject
    {
        private readonly VehicleService vehicleService;

        private string searchText = string.Empty;
        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                OnPropertyChanged();
            }
        }

        private string searchResult = "Sökresultat visas här...";
        public string SearchResult
        {
            get => searchResult;
            set
            {
                searchResult = value;
                OnPropertyChanged();
            }
        }

        public ICommand SearchCommand { get; }

        public SearchPageViewModel(VehicleService vehicleService)
        {
            this.vehicleService = vehicleService;
            SearchCommand = new Command(Search);
        }

        private void Search()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                SearchResult = "Ange ett registreringsnummer för att söka.";
                return;
            }

            var vehicle = vehicleService.FindByRegistrationNumber(SearchText.Trim());

            SearchResult = vehicle is null
                ? "Inget fordon hittades med det registreringsnumret."
                : $"Fordon hittat:\n" +
                  $"Registreringsnummer: {vehicle.RegistrationNumber}\n" +
                  $"Tillverkare: {vehicle.Manufacturer}\n" +
                  $"Modell: {vehicle.Model}\n" +
                  $"Årsmodell: {vehicle.Year}\n" +
                  $"Typ: {vehicle.VehicleTypeName}";
        }
    }
}
