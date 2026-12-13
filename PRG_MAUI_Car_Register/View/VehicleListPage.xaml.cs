using PRG_MAUI_Car_Register.ViewModel;

namespace PRG_MAUI_Car_Register.View
{
    public partial class VehicleListPage : ContentPage
    {
        public VehicleListPage(VehicleListPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
