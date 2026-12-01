
using Mobile_Motion_Tracker.Models;
using Mobile_Motion_Tracker.ViewModels;
using Microsoft.Maui.Devices.Sensors;
using System.Threading.Tasks;

namespace Mobile_Motion_Tracker
{
    public partial class MainPage : ContentPage
    {
        private MainViewModel viewModel = new MainViewModel();
        
        

        public MainPage()
        {
            InitializeComponent();
            BindingContext = viewModel;
            viewModel.ViewLatitude = "-";
            viewModel.ViewLongitude = "-";
        }
        private void acce_Toggled(object sender, ToggledEventArgs e)
        {
            if (Accelerometer.IsSupported)
            {
                viewModel.CallAcc();
                viewModel.AccIsOn();
            }
            else
            {
                viewModel.ViewAccIsOn = "Nem támogatott";
            }
        }  
        private async void getloc_Clicked(object sender, EventArgs e)
        {
            viewModel.CallGetLocation();
        }
 

        private void mycomp_Toggled(object sender, ToggledEventArgs e)
        {
            if (Compass.IsSupported)
            {
                viewModel.CallCompass();
                viewModel.CompIsOn();
            }
            else
            {
                viewModel.ViewCompIsOn = "Nem támogatott";
            }
        }
    }
}

