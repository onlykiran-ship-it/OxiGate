using Microsoft.Maui.Controls;
using Alprogcitra1.ViewModels;

namespace Alprogcitra1
{
    public partial class MainDashboardPage : ContentPage
    {
        public MainDashboardPage()
        {
            InitializeComponent();
            BindingContext = new MainDashboardViewModel();
        }
    }
}