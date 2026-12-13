using System.Collections.ObjectModel;
using PRG_MAUI_Car_Register.Model;

namespace PRG_MAUI_Car_Register.Services
{
    // Håller den gemensamma fordonslistan som alla sidor delar på
    public class VehicleService
    {
        public ObservableCollection<Vehicle> Vehicles { get; } = new();

        public void Add(Vehicle vehicle) => Vehicles.Add(vehicle);

        public Vehicle? FindByRegistrationNumber(string registrationNumber) =>
            Vehicles.FirstOrDefault(v =>
                string.Equals(v.RegistrationNumber, registrationNumber, StringComparison.OrdinalIgnoreCase));
    }
}
